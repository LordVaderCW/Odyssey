// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.Diagnostics
{
    /// <summary>Decoded bytecode locations and structural findings; no decompilation or script execution.</summary>
    public sealed class CompiledScriptInspection
    {
        /// <summary>Completed checks, warnings and errors.</summary>
        public DiagnosticReport Report { get; private set; }
        /// <summary>Decoded instructions up to the first unsupported or truncated instruction.</summary>
        public List<string> Instructions { get; private set; }
        /// <summary>Creates an empty inspection.</summary>
        public CompiledScriptInspection() { Report = new DiagnosticReport(); Instructions = new List<string>(); }
    }

    /// <summary>Bounded PC KotOR NCS header, instruction-boundary and branch-target inspection.</summary>
    public static class CompiledScriptInspector
    {
        private static readonly string[] Names = ("RESERVED CPDOWNSP RSADD CPTOPSP CONST ACTION LOGAND LOGOR INCOR EXCOR BOOLAND EQUAL NEQUAL GEQ GT LT LEQ SHLEFT SHRIGHT USHRIGHT ADD SUB MUL DIV MOD NEG COMP MOVSP UNSUPPORTED JMP JSR JZ RETN DESTRUCT NOT DECSP INCSP JNZ CPDOWNBP CPTOPBP DECBP INCBP SAVEBP RESTOREBP STORE_STATE NOP").Split(' ');

        /// <param name="data">Original NCS bytes; never modified.</param>
        /// <param name="nwscriptSource">The selected game's nwscript.nss for action names, or null for numeric IDs.</param>
        public static CompiledScriptInspection Inspect(byte[] data, string nwscriptSource = null)
        {
            if(data==null) throw new ArgumentNullException("data");
            var result=new CompiledScriptInspection(); var r=result.Report;
            r.Notes.Add("This checks compiled script structure, not what the script does. Invalid arguments or runtime behavior may still cause problems in the game.");
            string[] actions=null;
            try
            {
                if(nwscriptSource!=null)
                {
                    if(nwscriptSource.Length>8*1024*1024) throw new InvalidDataException("Action definitions exceed 8 MiB.");
                    string clean=Regex.Replace(nwscriptSource,@"/\*[\s\S]*?\*/|//[^\r\n]*", "", RegexOptions.None,TimeSpan.FromSeconds(2));
                    actions=Regex.Matches(clean,@"\b(?:void|int|float|string|object|vector|location|effect|event|talent|action)\s+(\w+)\s*\([^;{}]*\)\s*;",RegexOptions.None,TimeSpan.FromSeconds(2)).Cast<Match>().Select(m=>m.Groups[1].Value).ToArray();
                    if(actions.Length==0) throw new InvalidDataException("No engine action prototypes in supplied nwscript source.");
                    r.Checks.Add("Action IDs use the supplied game's nwscript prototype order ("+actions.Length+" actions).");
                }
                else r.SkippedChecks.Add("Game action names and IDs: select a game installation to check them against its script definitions. Actions are shown as numbers for now.");
                if(data.Length<13 || data.Length>16*1024*1024 || Encoding.ASCII.GetString(data,0,8)!="NCS V1.0" || data[8]!=0x42)
                    throw new InvalidDataException("Invalid, truncated, or oversized NCS V1.0 header (limit 16 MiB).");
                Func<int,int> i32=pos=>unchecked((data[pos]<<24)|(data[pos+1]<<16)|(data[pos+2]<<8)|data[pos+3]);
                Func<int,int> u16=pos=>(data[pos]<<8)|data[pos+1];
                int end=i32(9);
                if(end<13 || end>data.Length) throw new InvalidDataException("NCS declared length is outside the file.");
                if(end<data.Length) r.Warn("Trailing bytes follow the declared NCS length and were not interpreted.");
                r.Checks.Add("NCS signature, version, marker and declared length.");
                var offsets=new HashSet<int>(); var targets=new List<long>();
                int p=13;
                while(p<end)
                {
                    if(offsets.Count>=1000000) throw new InvalidDataException("Instruction limit exceeded.");
                    if(end-p<2) throw new InvalidDataException("Truncated instruction header at "+p);
                    int start=p, op=data[p++], q=data[p++], size=0; string operand="";
                    if(op==0 || op==0x1c || op>0x2d) throw new InvalidDataException("Unsupported opcode "+op.ToString("X2")+" at "+start);
                    if(op==1 || op==3 || op==0x26 || op==0x27) size=6;
                    else if(op==4)
                    {
                        if(q==5) { if(end-p<2) throw new InvalidDataException("Truncated string length."); size=2+u16(p); }
                        else if(q==3 || q==4 || q==6) size=4;
                        else throw new InvalidDataException("Unsupported constant qualifier at "+start);
                    }
                    else if(op==5) size=3;
                    else if(op==0x1d || op==0x1e || op==0x1f || op==0x25 || op==0x1b || op==0x23 || op==0x24 || op==0x28 || op==0x29) size=4;
                    else if(op==0x21) size=6;
                    else if(op==0x2c) size=8;
                    else if((op==0x0b || op==0x0c) && q==0x24) size=2;
                    if(size>end-p) throw new InvalidDataException("Truncated operand at "+start);
                    if(op==5)
                    {
                        int id=u16(p);
                        operand="action="+id+" args="+data[p+2];
                        if(actions!=null)
                        {
                            if(id>=actions.Length) r.Error("Engine action ID out of range at "+start+": "+id);
                            else operand=actions[id]+" "+operand;
                        }
                    }
                    else if(op==0x1d || op==0x1e || op==0x1f || op==0x25)
                    {
                        long target=(long)start+i32(p); targets.Add(target); operand="-> "+target.ToString("X6");
                    }
                    else if(op==4 && q==5) operand="string bytes="+u16(p);
                    else if(size>0) operand=BitConverter.ToString(data,p,size);
                    offsets.Add(start);
                    result.Instructions.Add(start.ToString("X6")+"  "+Names[op]+" / "+q.ToString("X2")+"  "+operand);
                    p+=size;
                }
                foreach(long target in targets) if(target<13 || target>Int32.MaxValue || !offsets.Contains((int)target)) r.Error("Branch target is not an instruction boundary: "+target);
                r.Checks.Add(result.Instructions.Count+" instruction boundaries and "+targets.Count+" branch destinations checked.");
            }
            catch(Exception error) { r.Error(error.Message); }
            return result;
        }
    }
}
