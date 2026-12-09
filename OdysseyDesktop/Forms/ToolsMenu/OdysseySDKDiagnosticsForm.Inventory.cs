// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseySDKDiagnosticsForm
    {
        private void RenderSnapshot(SdkInspectionSnapshot snapshot)
        {
            Snapshot = snapshot; lblSDKStatusValue.Text = session.App.IsInitialized ? "Initialized; checks separate" : "Not initialized"; lblSDKVersionValue.Text = snapshot.Version; lblRuntimeValue.Text = "CLR "+snapshot.Runtime+" / "+snapshot.ProcessBits+"-bit"; lblSubsystemCountValue.Text = snapshot.Namespaces.Count+" namespaces";
            lvwSystemOverview.Items.Clear(); Action<string,string> row = (name,value) => lvwSystemOverview.Items.Add(new ListViewItem(new[] { name,value }) { Tag = new { Name = name,Value = value } });
            row("Captured UTC",snapshot.CapturedUtc.ToString("o")); row("SDK version",snapshot.Version); row("SDK assembly",snapshot.SdkPath); row("CLR version",snapshot.Runtime); row("Process architecture",snapshot.ProcessBits+"-bit"); row("Public SDK types",snapshot.PublicTypes.ToString()); row("SDK namespace groups",snapshot.Namespaces.Count.ToString()); row("Loaded assemblies",snapshot.Assemblies.Count.ToString()); row("Mod workspace",session.App.Context.Mods.RootDirectory); row("Desktop target game",session.GameIndex < 0 ? "None selected" : "K"+(session.GameIndex+1));
            for (int i = 0;i < 2;i++) { var game = session.App.GetGame(i); row("K"+(i+1)+" installation",String.IsNullOrEmpty(game.DirectoryPath) ? "Not configured" : game.DirectoryPath); row("K"+(i+1)+" KEY availability",game.IsAvailable ? "Available; contents not validated here" : "Unavailable or not configured"); }
            row("Inventory coverage","Public API and loaded metadata only; no plug-in activation or game execution.");
            lvwSubsystems.BeginUpdate(); lvwSubsystems.Items.Clear(); foreach (var item in snapshot.Namespaces) lvwSubsystems.Items.Add(new ListViewItem(new[] { item.Name,item.Category,item.Version,item.Status,item.Description }) { Tag = View(item) }); lvwSubsystems.EndUpdate();
            lvwAssemblies.BeginUpdate(); lvwAssemblies.Items.Clear(); foreach (var item in snapshot.Assemblies) lvwAssemblies.Items.Add(new ListViewItem(new[] { item.Name,item.Version,item.Runtime,item.Architecture,item.Status,item.Location }) { Tag = View(item) }); lvwAssemblies.EndUpdate();
            lvwCapabilities.BeginUpdate(); lvwCapabilities.Items.Clear(); foreach (var item in snapshot.Capabilities) lvwCapabilities.Items.Add(new ListViewItem(new[] { item.Name,item.Category,item.Status,"Odyssey SDK",item.Description }) { Tag = View(item) }); lvwCapabilities.EndUpdate(); foreach (string problem in snapshot.Problems) Log(problem);
        }
        private static object View(SdkInspectionRow item) => new { item.Name,item.Category,item.Version,item.Status,item.Description,item.Location,item.Runtime,item.Architecture };
        public void RefreshPerformance()
        {
            Performance = SdkDiagnosticsService.SamplePerformance(); var sample = Performance; lvwPerformance.BeginUpdate(); lvwPerformance.Items.Clear();
            Action<string,string,string,string,string> add = (metric,current,peak,unit,description) => lvwPerformance.Items.Add(new ListViewItem(new[] { metric,current,peak,unit,description }) { Tag = new { Metric = metric,Current = current,Peak = peak,Unit = unit,Description = description,CapturedUtc = sample.CapturedUtc } });
            add("Working set",sample.WorkingSet.ToString("N0"),sample.PeakWorkingSet.ToString("N0"),"bytes","Resident process memory; peak is since process start."); add("Private memory",sample.PrivateBytes.ToString("N0"),"—","bytes","Current private process memory."); add("Managed allocation estimate",sample.ManagedBytes.ToString("N0"),"—","bytes","GC.GetTotalMemory(false); no collection is forced."); add("Lifetime CPU time",sample.CpuSeconds.ToString("0.000"),"—","seconds","Total processor time, not instantaneous CPU percentage."); add("Threads",sample.Threads.ToString(),"—","count","Threads in this host process."); add("GC generation 0",sample.Gen0.ToString(),"—","collections","Lifetime generation-0 collection count."); add("GC generation 1",sample.Gen1.ToString(),"—","collections","Lifetime generation-1 collection count."); add("GC generation 2",sample.Gen2.ToString(),"—","collections","Lifetime generation-2 collection count."); lvwPerformance.EndUpdate();
        }
    }
}
