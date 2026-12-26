// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Invoked by OdysseyLipSync.exe --run-regressions <log> <project.odyl>.
using System;
using System.IO;
using System.Threading;
using OdysseyLipSync.Application;
using Odyssey.Classes.Systems.Dialogue.Serialization;
public static class GenerateDNAProjectTake
{
    public static int Main(string[] args)
    {
        try
        {
            var project=ProductionWorkflow.Open(args[1]);
            if(project.Manifest.Clips.Count==0)throw new InvalidOperationException("Project has no recording.");
            var clip=project.Manifest.Clips[0];
            project.Generate(clip,CancellationToken.None,Console.WriteLine);
            project.Export(clip,CancellationToken.None);
            var saved=DialogueProjectSerializer.Load(project.ClipPath(clip,"recording.json"));
            Console.WriteLine("Project: "+project.ProjectFilePath);
            Console.WriteLine("Curves: "+saved.Lines[0].Animation.Curves.Count);
            Console.WriteLine("CSV: "+project.ClipPath(clip,"curves.csv"));
            Console.WriteLine("Audio: "+project.ClipPath(clip,"unreal-audio.wav"));
            return 0;
        }
        catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
