// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Validates original BWM pathfinding arrays; does not rebuild them or simulate navigation.</summary>
    public static class WalkmeshDiagnostics
    {
        /// <summary>Checks geometry, adjacency, boundaries, perimeters and AABB links. Optional room count bounds transition indices.</summary>
        public static DiagnosticReport Inspect(byte[] data, int? layoutRoomCount = null)
        {
            if (data == null) throw new ArgumentNullException("data");
            if (layoutRoomCount.HasValue && layoutRoomCount.Value < 0) throw new ArgumentOutOfRangeException("layoutRoomCount");
            var r = new DiagnosticReport();
            r.Notes.Add("This checks the walkmesh data. Walking between rooms and movement in the game still need testing.");
            if (!layoutRoomCount.HasValue) r.SkippedChecks.Add("Room destinations: supply the layout room count to check that exits point to existing rooms.");
            try
            {
                if (data.Length < 136 || data.Length > 64 * 1024 * 1024) throw new InvalidDataException("BWM must contain a complete header and be at most 64 MiB.");
                Func<int,int> read = p => BitConverter.ToInt32(data, p);
                Action<int,int,int> range = (arrayOffset,arrayCount,stride) => {
                    if (arrayCount < 0 || arrayOffset < 0 || (arrayCount > 0 && arrayOffset < 136) || arrayOffset > data.Length || (long)arrayCount * stride > data.Length - arrayOffset)
                        throw new InvalidDataException("Pathfinding array outside file bounds.");
                };
                int count=read(112), offset=read(116), edges=read(120), edgeOffset=read(124), loops=read(128), loopOffset=read(132);
                range(offset,count,12); range(edgeOffset,edges,8); range(loopOffset,loops,4);
                var m = new clsBWM(data);
                r.Checks.Add("Header, geometry and pathfinding array bounds.");
                if (count > m.FaceCount) throw new InvalidDataException("More adjacency rows than faces.");
                // Placeable/door meshes can omit area pathfinding data entirely.
                if (read(8) != 1 && count == 0 && edges == 0 && loops == 0)
                    r.Notes.Add("This door/placeable mesh has no area navigation data; area edge checks do not apply.");
                int boundary=0;
                for(int i=0;i<count*3;i++)
                {
                    int target=read(offset+i*4);
                    if(target == -1) { boundary++; continue; }
                    if(target<0 || target>=count*3) { r.Error("Adjacency out of range at edge "+i); continue; }
                    if(target/3==i/3) r.Error("Self adjacency at edge "+i);
                    if(read(offset+target*4)!=i) r.Error("Nonreciprocal adjacency at edge "+i);
                    var a=m.GetFaceVertices(i/3); var b=m.GetFaceVertices(target/3);
                    if(!((Close(a[i%3],b[target%3]) && Close(a[(i+1)%3],b[(target+1)%3])) ||
                         (Close(a[i%3],b[(target+1)%3]) && Close(a[(i+1)%3],b[target%3])))) r.Error("Adjacency joins different geometry at edge "+i);
                }
                r.Checks.Add("Adjacency ranges, reciprocity and shared-edge geometry.");
                var used=new HashSet<int>();
                for(int i=0;i<edges;i++)
                {
                    int edge=read(edgeOffset+i*8), room=read(edgeOffset+i*8+4);
                    if(!used.Add(edge)) r.Error("Duplicate boundary edge "+edge);
                    if(edge<0 || edge>=count*3) r.Error("Boundary edge out of range: "+edge);
                    else if(read(offset+edge*4)!=-1) r.Error("Boundary edge has a neighbor: "+edge);
                    if(room < -1 || (layoutRoomCount.HasValue && room>=layoutRoomCount.Value)) r.Error("Invalid transition room at boundary edge "+edge);
                }
                if(used.Count!=boundary) r.Error("Boundary edge array does not cover all open adjacency edges.");
                int previous=0;
                for(int i=0;i<loops;i++) { int end=read(loopOffset+i*4); if(end<=previous || end>edges) r.Error("Invalid perimeter endpoint at index "+i); previous=end; }
                if(previous!=edges) r.Error("Perimeters do not consume all boundary edges.");
                r.Checks.Add("Boundary edge references/coverage and perimeter ranges.");
                var visited=new HashSet<int>(); var faces=new HashSet<int>(); var todo=new Stack<int>();
                if(m.AABBCount>0) todo.Push(0);
                while(todo.Count>0)
                {
                    int id=todo.Pop();
                    if(id<0 || id>=m.AABBCount) { r.Error("AABB child out of range: "+id); continue; }
                    if(!visited.Add(id)) { r.Error("Cyclic or multiply referenced AABB node: "+id); continue; }
                    var node=m.AABB_Nodes[id];
                    if(!Finite(node.BBox_Min) || !Finite(node.BBox_Max) || node.BBox_Min.x>node.BBox_Max.x || node.BBox_Min.y>node.BBox_Max.y || node.BBox_Min.z>node.BBox_Max.z) r.Error("Invalid AABB bounds: "+id);
                    if(node.IsLeaf)
                    {
                        int face=node.LeafFacePartNumber;
                        if(face>=m.FaceCount) { r.Error("AABB leaf face out of range: "+face); continue; }
                        if(!faces.Add(face)) r.Error("Repeated AABB leaf face: "+face);
                        foreach(var v in m.GetFaceVertices(face))
                            if(v.x<node.BBox_Min.x-.001 || v.x>node.BBox_Max.x+.001 || v.y<node.BBox_Min.y-.001 || v.y>node.BBox_Max.y+.001 || v.z<node.BBox_Min.z-.001 || v.z>node.BBox_Max.z+.001) r.Error("AABB bounds miss face: "+face);
                    }
                    else if(node.IsBranch) { todo.Push(node.LeftNodeArrayIndex); todo.Push(node.RightNodeArrayIndex); }
                    else r.Error("Invalid AABB face marker: "+id);
                }
                if(visited.Count!=m.AABBCount) r.Error("Unreachable AABB nodes.");
                if(m.AABBCount>0 && faces.Count!=m.FaceCount) r.Error("AABB tree does not cover all faces.");
                if(m.AABBCount==0 && m.FaceCount>0) r.Warn("No AABB tree present; face coverage was not verified.");
                r.Checks.Add("AABB graph, finite bounds, reachability and leaf references where present.");
                if(layoutRoomCount.HasValue) r.Checks.Add("Transition room indices against supplied layout room count.");
            }
            catch (Exception error) { r.Error(error.Message); }
            return r;
        }
        private static bool Close(clsBWM.vert a, clsBWM.vert b) { return Math.Abs(a.x-b.x)+Math.Abs(a.y-b.y)+Math.Abs(a.z-b.z)<.001; }
        private static bool Finite(clsBWM.vert v) { return !(Single.IsNaN(v.x)||Single.IsNaN(v.y)||Single.IsNaN(v.z)||Single.IsInfinity(v.x)||Single.IsInfinity(v.y)||Single.IsInfinity(v.z)); }
    }
}
