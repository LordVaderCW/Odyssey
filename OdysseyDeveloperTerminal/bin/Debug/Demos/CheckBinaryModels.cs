// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
// Run after selecting a KotOR I game: sdk run "Demos/CheckBinaryModels.cs"
// Reads game resources and exercises malformed copies in memory. Writes no game or project files.
if(session.GameIndex!=0)throw new InvalidOperationException("Select KotOR I for these known sample assertions.");
string[] names={"plc_crate","plc_footlker","c_drdastro","c_gizka"};
int[] faces={218,80,1422,1216};
for(int i=0;i<names.Length;i++)
{
    byte[] mdl=session.App.GetGameResource(0,names[i],"mdl"),mdx=session.App.GetGameResource(0,names[i],"mdx");
    var model=BinaryModel.Read(mdl,mdx,false);
    if(model.FaceCount!=faces[i])throw new InvalidDataException("Unexpected triangle count: "+names[i]);
    ModelVector3 min,max;model.GetWorldBounds(out min,out max);
    if(!min.IsFinite||!max.IsFinite||max.Z-min.Z<=0)throw new InvalidDataException("Invalid bounds: "+names[i]);
    Console.WriteLine("PASS: "+names[i]+" / "+model.FaceCount+" triangles / height "+(max.Z-min.Z)+" metres");
    var broken=new List<byte[]>();
    broken.Add(mdl.Take(80).ToArray());
    byte[] invalidRoot=(byte[])mdl.Clone();Buffer.BlockCopy(BitConverter.GetBytes(Int32.MaxValue),0,invalidRoot,52,4);broken.Add(invalidRoot);
    byte[] invalidName=(byte[])mdl.Clone();int root=BitConverter.ToInt32(mdl,52)+12;invalidName[root+4]=255;invalidName[root+5]=255;broken.Add(invalidName);
    foreach(byte[] invalid in broken)
    {
        bool rejected=false;try{BinaryModel.Read(invalid,mdx,false);}catch(InvalidDataException){rejected=true;}
        if(!rejected)throw new Exception("Malformed model was accepted.");
    }
    bool truncatedRejected=false;try{BinaryModel.Read(mdl,new byte[0],false);}catch(InvalidDataException){truncatedRejected=true;}
    if(!truncatedRejected)throw new Exception("Truncated MDX was accepted.");
}
Console.WriteLine("PASS: all four sample models and 16 malformed-input cases.");
