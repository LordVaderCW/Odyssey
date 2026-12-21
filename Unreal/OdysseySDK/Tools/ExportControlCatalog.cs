// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Compile against the current Odyssey.dll; argument 1 is the generated .inl path.
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue.Expressions;
class ExportControlCatalog
{
    static string Quote(string value){return "TEXT(\""+value.Replace("\\","\\\\").Replace("\"","\\\"")+"\")";}
    static void Main(string[] args)
    {
        var text=new StringBuilder("// Generated from FacialLayerAuthoring.Controls by Tools/ExportControlCatalog.cs.\nstatic const TMap<FName,TArray<FName>> OdysseyControlCatalog={\n");
        foreach(var control in FacialLayerAuthoring.Controls)
        {
            string group=control.Positive.Group=="Head Position"?"Neck Position":control.Positive.Group;
            var names=new SortedSet<string>();
            foreach(var layer in new[]{control.Positive,control.Negative})if(layer!=null)foreach(var pair in layer.Pose)
                names.Add(pair.Key.StartsWith("ODYSSEY_head_",StringComparison.Ordinal)?"head":pair.Key);
            if(control.Positive.Id=="Neutral")names.Add("*");
            text.Append("    {").Append(Quote(group+" / "+control.Name)).Append(",{");
            bool comma=false;foreach(string name in names){if(comma)text.Append(',');text.Append(Quote(name));comma=true;}
            text.Append("}},\n");
        }
        text.Append("};\n");File.WriteAllText(args[0],text.ToString(),new UTF8Encoding(false));
    }
}
