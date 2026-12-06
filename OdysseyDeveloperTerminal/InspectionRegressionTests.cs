// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Global.Settings;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;

namespace OdysseyDeveloperTerminal
{
    internal static class InspectionRegressionTests
    {
        private static int checks;
        private static void Check(bool value,string message) { if(!value) throw new InvalidOperationException(message); checks++; }
        private static void Reject(Action action,string message) { bool failed=false; try { action(); } catch(InvalidDataException) { failed=true; } Check(failed,message); }
        private static void I(byte[] b,int p,int value) { Buffer.BlockCopy(BitConverter.GetBytes(value),0,b,p,4); }
        private static void F(byte[] b,int p,float value) { Buffer.BlockCopy(BitConverter.GetBytes(value),0,b,p,4); }
        internal static int Run(string root)
        {
            checks=0;
            TestModels(); TestWalkmesh(); TestNcs(); TestHeaders();
            TestDependencies(Directory.CreateDirectory(Path.Combine(root,"inspection")).FullName);
            TestScriptsAndPrompt(root);
            return checks;
        }
        private static void TestModels()
        {
            byte[] mdl=new byte[4108], mdx=new byte[36]; I(mdl,4,4096); I(mdl,8,36);
            Encoding.ASCII.GetBytes("fixture").CopyTo(mdl,20); I(mdl,52,196); I(mdl,196,3280); I(mdl,200,4);
            string[] names={"root","duplicate","mesh","leaf"};
            for(int i=0;i<4;i++) { I(mdl,12+3280+4*i,3300+i*32); Encoding.ASCII.GetBytes(names[i]).CopyTo(mdl,12+3300+i*32); }
            int[] nameIds={0,1,2,1,3};
            for(int i=0;i<5;i++)
            {
                int p=12+196+i*512; mdl[p]=(byte)(i==2?33:1); mdl[p+4]=(byte)nameIds[i]; F(mdl,p+28,1);
                F(mdl,p+16,i==1?10:i==3?20:i==2?1:i==4?2:0);
                if(i==0 || i==1 || i==3) {
                    I(mdl,p+44,3000+i*12); I(mdl,p+48,i==0?2:1);
                    I(mdl,12+3000+i*12,196+(i==0?1:i+1)*512);
                    if(i==0) I(mdl,12+3004,196+3*512);
                }
            }
            int mesh=12+196+2*512+80;
            mdl[mesh+313]=1; mdl[mesh+304]=3; I(mdl,mesh+8,2800); I(mdl,mesh+12,1);
            I(mdl,mesh+252,12); I(mdl,mesh+272,-1); mdl[12+2800+28]=1; mdl[12+2800+30]=2;
            F(mdx,12,1); F(mdx,28,1);
            var model=BinaryModel.Read(mdl,mdx,true);
            Check(model.Nodes[1].Name==model.Nodes[3].Name && model.Nodes[2].ParentIndex==1 && model.Nodes[4].ParentIndex==3,"Binary duplicate names lost parent identity");
            Check(model.GetWorldPosition(2).X==11 && model.GetWorldPosition(4).X==22,"Binary transforms use the wrong parent");
            model.Nodes.Reverse(); model.Validate();
            Check(model.GetWorldPosition(model.Nodes.FindIndex(n=>n.Name=="mesh")).X==11,"Reordering nodes broke stable parent identity");
            var node=model.Nodes[0]; var previous=node.ParentNode;
            node.ParentNode=node; Reject(()=>model.Validate(),"Explicit cycle accepted");
            node.ParentNode=new ModelNode("external","dummy"); Reject(()=>model.Validate(),"External parent accepted"); node.ParentNode=previous;
            byte[] bad=(byte[])mdl.Clone(); I(bad,12+3000,196); Reject(()=>BinaryModel.Read(bad,mdx,true),"Cyclic binary child pointer accepted");
            I(bad,12+3000,9000); Reject(()=>BinaryModel.Read(bad,mdx,true),"Out-of-file binary child pointer accepted");
            var named=new ModelDocument(); named.Nodes.Add(new ModelNode("root","dummy")); named.Nodes.Add(new ModelNode("child","dummy") {ParentName="root"}); named.Validate();
            Check(named.Nodes[1].ParentIndex==0,"Named ASCII hierarchy regressed");
            named.Nodes.Add(new ModelNode("root","dummy")); Reject(()=>named.Validate(),"Ambiguous named parent silently accepted");
        }
        private static byte[] Walkmesh()
        {
            byte[] b=new byte[288]; Encoding.ASCII.GetBytes("BWM V1.0").CopyTo(b,0); I(b,8,1);
            I(b,72,3); I(b,76,136); I(b,80,1); I(b,84,172); I(b,88,184); I(b,92,188); I(b,96,200);
            I(b,100,1); I(b,104,204); I(b,112,1); I(b,116,248); I(b,120,3); I(b,124,260); I(b,128,1); I(b,132,284);
            F(b,148,1); F(b,164,1); I(b,176,1); I(b,180,2); F(b,196,1);
            F(b,216,1); F(b,220,1); I(b,232,4); I(b,240,-1); I(b,244,-1);
            for(int i=0;i<3;i++) { I(b,248+i*4,-1); I(b,260+i*8,i); I(b,264+i*8,-1); } I(b,284,3); return b;
        }
        private static void TestWalkmesh()
        {
            byte[] good=Walkmesh(); Check(WalkmeshDiagnostics.Inspect(good,1).Passed,"Valid pathfinding fixture rejected");
            foreach(var edit in new[]{Tuple.Create(116,Int32.MaxValue),Tuple.Create(248,3),Tuple.Create(248,1),Tuple.Create(260,8),Tuple.Create(284,4),Tuple.Create(228,-1),Tuple.Create(228,1),Tuple.Create(264,1)})
            { byte[] bad=(byte[])good.Clone(); I(bad,edit.Item1,edit.Item2); Check(!WalkmeshDiagnostics.Inspect(bad,1).Passed,"Malformed pathfinding accepted at "+edit.Item1); }
            Check(!WalkmeshDiagnostics.Inspect(good.Take(287).ToArray()).Passed,"Truncated perimeter accepted");
            // Two spatially different triangles with reciprocal adjacency still cannot be neighbors.
            byte[] wrong=new byte[360]; Buffer.BlockCopy(good,0,wrong,0,good.Length);
            I(wrong,80,2); I(wrong,84,288); I(wrong,88,312); I(wrong,100,0); I(wrong,112,2); I(wrong,116,320); I(wrong,120,0); I(wrong,128,0);
            I(wrong,288,0); I(wrong,292,1); I(wrong,296,2); I(wrong,300,0); I(wrong,304,1); I(wrong,308,2);
            for(int i=0;i<6;i++) I(wrong,320+i*4,-1); I(wrong,320,4); I(wrong,336,0);
            Check(WalkmeshDiagnostics.Inspect(wrong).Errors.Any(e=>e.Contains("different geometry")),"Reciprocity alone accepted different edges");
        }
        private static byte[] Ncs(params byte[] code)
        {
            byte[] b=new byte[13+code.Length]; Encoding.ASCII.GetBytes("NCS V1.0").CopyTo(b,0); b[8]=0x42;
            b[9]=(byte)(b.Length>>24); b[10]=(byte)(b.Length>>16); b[11]=(byte)(b.Length>>8); b[12]=(byte)b.Length; code.CopyTo(b,13); return b;
        }
        private static void TestNcs()
        {
            Check(CompiledScriptInspector.Inspect(Ncs(0x1d,0,0,0,0,6,0x20,0)).Report.Passed,"Valid branch rejected");
            Check(!CompiledScriptInspector.Inspect(Ncs(0x1d,0,0,0,0,5,0x20,0)).Report.Passed,"Interior branch accepted");
            Check(!CompiledScriptInspector.Inspect(Ncs(4,5,0,9,65)).Report.Passed,"Truncated string accepted");
            Check(!CompiledScriptInspector.Inspect(Ncs(0xfe,0)).Report.Passed,"Unknown opcode accepted");
            var a=CompiledScriptInspector.Inspect(Ncs(5,0,0,1,0,0x20,0),"void First(); void Second();");
            var b=CompiledScriptInspector.Inspect(Ncs(5,0,0,1,0,0x20,0),"void Other(); void Different();");
            Check(a.Report.Passed && a.Instructions[0].Contains("Second") && b.Instructions[0].Contains("Different"),"Action names do not follow selected definitions");
            Check(!CompiledScriptInspector.Inspect(Ncs(5,0,0,2,0),"void Only();").Report.Passed,"Unknown action ID accepted");
        }
        private static void TestHeaders()
        {
            Check(ResourceHeaderInspector.Inspect("save.sav",Encoding.ASCII.GetBytes("MOD V1.0")).Passed,"Legitimate MOD save header rejected");
            Check(!ResourceHeaderInspector.Inspect("creature.utc",Encoding.ASCII.GetBytes("UTI V3.2")).Passed,"Wrong GFF type accepted");
            Check(!ResourceHeaderInspector.Inspect("room.wok",new byte[4]).Passed,"Short BWM signature accepted");
            var skipped=ResourceHeaderInspector.Inspect("room.mdx",new byte[20]);
            Check(skipped.SkippedChecks.Count==1 && skipped.Warnings.Count==0,"Headerless data must be marked untested, not warned or validated");
            var g=new clsGFF(1); g.AddFieldToStructure(g.RootStructure,"TemplateResRef",GFFField.GFF_CResRef,"different");
            var result=ResourceHeaderInspector.Inspect("creature.utc",g.ToByteArray("UTC "));
            Check(result.Passed && result.Warnings.Any(w=>w.Contains("\"different\"") && w.Contains("\"creature\"") && w.Contains("before changing")),"Name difference must identify both names and the next review step");
        }
        private static void TestDependencies(string root)
        {
            string game=Directory.CreateDirectory(Path.Combine(root,"game")).FullName;
            string over=Directory.CreateDirectory(Path.Combine(game,"Override")).FullName;
            string modules=Directory.CreateDirectory(Path.Combine(game,"Modules")).FullName;
            byte[] key=new byte[64]; Encoding.ASCII.GetBytes("KEY V1  ").CopyTo(key,0); I(key,16,64); I(key,20,64); File.WriteAllBytes(Path.Combine(game,"chitin.key"),key);
            var context=new OdysseyContext(new Options {defaultKotORLocation2=game});
            var g=new clsGFF(1); g.AddFieldToStructure(g.RootStructure,"TemplateResRef",GFFField.GFF_CResRef,"placed");
            g.AddFieldToStructure(g.RootStructure,"Appearance_Type",GFFField.GFF_word,(ushort)8001);
            g.AddFieldToStructure(g.RootStructure,"ScriptSpawn",GFFField.GFF_CResRef,"elsewhere");
            string creature=Path.Combine(root,"placed.utc"); File.WriteAllBytes(creature,g.ToByteArray("UTC "));
            string unused=Path.Combine(root,"unused.utc"); File.WriteAllBytes(unused,g.ToByteArray("UTC "));
            var git=new clsGFF(1); var placements=git.GetOrCreateList("","Creature List"); var placed=new GFF_Struct(0,4);
            git.AddFieldToStructure(placed,"TemplateResRef",GFFField.GFF_CResRef,"placed"); git.AddListElement(placements,placed);
            string area=Path.Combine(root,"area.git"); File.WriteAllBytes(area,git.ToByteArray("GIT "));
            var table=new DataTable(); table.Columns.Add("(Row Label)"); table.Columns.Add("label"); table.Rows.Add("0","first"); table.Rows.Add("8001","sparse");
            File.WriteAllBytes(Path.Combine(over,"appearance.2da"),cls2DABinarySerializer.Serialize(table));
            string script=Path.Combine(root,"elsewhere.ncs"); File.WriteAllBytes(script,Ncs(0x20,0));
            clsERF.CreateArchive(Path.Combine(modules,"other.mod"),"MOD",UInt32.MaxValue,new ERFLocalizedString[0],new[]{script});
            string module=Path.Combine(root,"test.mod"); clsERF.CreateArchive(module,"MOD",UInt32.MaxValue,new ERFLocalizedString[0],new[]{creature,unused,area});
            var r=ModDependencyInspector.Inspect(context,1,module);
            Check(r.Passed,"Valid GFF module failed structurally: "+String.Join(";",r.Errors.ToArray()));
            Check(r.Warnings.Any(w=>w.Contains("elsewhere.ncs") && w.Contains("not globally available")),"Other module treated as global");
            Check(!r.Warnings.Any(w=>w.Contains("Appearance_Type")),"Sparse row label treated as physical index");
            Check(r.Checks.Any(c=>c.Contains("placed.utc [initially placed]")) && r.Checks.Any(c=>c.Contains("unused.utc [not initially placed")),"Placement provenance missing");
            File.Copy(script,Path.Combine(over,"elsewhere.ncs")); table.Rows.RemoveAt(1); File.WriteAllBytes(Path.Combine(over,"appearance.2da"),cls2DABinarySerializer.Serialize(table));
            r=ModDependencyInspector.Inspect(context,1,module);
            Check(!r.Warnings.Any(w=>w.Contains("elsewhere.ncs")) && r.Checks.Any(c=>c.IndexOf("override",StringComparison.OrdinalIgnoreCase)>=0 && c.Contains("elsewhere.ncs")),"Override precedence missing");
            Check(r.Warnings.Any(w=>w.Contains("Appearance_Type=8001")),"Missing appearance row not reported");
        }
        private static void TestScriptsAndPrompt(string root)
        {
            using(var shell=new TerminalShell())
            {
                foreach(string name in new[]{"first invalid.cs","second invalid.cs"})
                {
                    string path=Path.Combine(root,name); File.WriteAllText(path,"// line one\nthis is invalid code;\n");
                    var savedOut=Console.Out; var savedError=Console.Error; var capture=new StringWriter(); int code;
                    try { Console.SetOut(capture); Console.SetError(capture); code=shell.ExecuteLine("sdk run \""+path+"\""); }
                    finally { Console.SetOut(savedOut); Console.SetError(savedError); }
                    Check(code!=0 && capture.ToString().IndexOf(path+"(2,",StringComparison.OrdinalIgnoreCase)>=0,"Diagnostic source path/line lost: "+capture);
                }
            }
            var prompt=new InteractivePrompt(new object(),new StringReader(""));
            foreach(char c in "versin") prompt.ApplyKey(new ConsoleKeyInfo(c,ConsoleKey.A,false,false,false));
            prompt.ApplyKey(new ConsoleKeyInfo('\0',ConsoleKey.LeftArrow,false,false,false));
            prompt.ApplyKey(new ConsoleKeyInfo('o',ConsoleKey.O,false,false,false));
            Check(prompt.PendingText=="version","Local caret editing failed");
            var saved=Console.Out; var output=new StringWriter();
            try { Console.SetOut(output); prompt.BeginConnection("version"); prompt.EndConnection(); }
            finally { Console.SetOut(saved); }
            Check(prompt.PendingText=="version" && output.ToString().Split(new[]{"odyssey>"},StringSplitOptions.None).Length==2,"Remote output duplicated prompt or discarded input");
            Check(prompt.ApplyKey(new ConsoleKeyInfo('\r',ConsoleKey.Enter,false,false,false)),"Enter did not submit preserved input");
        }
    }
}
