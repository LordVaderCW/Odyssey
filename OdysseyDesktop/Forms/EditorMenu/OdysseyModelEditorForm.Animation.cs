// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Models;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm
    {
        private readonly Stopwatch animationClock = new Stopwatch();
        private void InitializeAnimation()
        {
            ConfigureList(lvwAnimations, "Animation", "Length", "Transition", "Events");
            lvwAnimations.SelectedIndexChanged += delegate { if (!rendering && preview != null && lvwAnimations.SelectedItems.Count > 0) Run(() => { int index = (int)lvwAnimations.SelectedItems[0].Tag; preview.SelectAnimation(index); RefreshTimeline(); pnlViewport.Invalidate(); }); };
            lvwAnimations.DoubleClick += delegate { Run(EditAnimationSource); };
            Wire(() => { if (!preview.Animation.HasClip && model.AnimationCount > 0) preview.SelectAnimation(0); preview.Play(); animationClock.Restart(); tmrAnimation.Start(); }, tsbPlay, mnuAnimationPlay);
            Wire(() => { preview.Pause(); tmrAnimation.Stop(); RefreshTimeline(); }, tsbPause, mnuAnimationPause);
            Wire(() => { preview.Stop(); tmrAnimation.Stop(); RefreshTimeline(); pnlViewport.Invalidate(); }, tsbStop, mnuAnimationStop);
            Wire(() => Seek(0), tsbFirstFrame); Wire(() => Seek(preview.Animation.Duration), tsbLastFrame); Wire(() => Seek(preview.Animation.Position - 1.0 / 30), tsbPreviousFrame); Wire(() => Seek(preview.Animation.Position + 1.0 / 30), tsbNextFrame);
            trkAnimationTimeline.Minimum = 0; trkAnimationTimeline.Maximum = 10000; trkAnimationTimeline.Scroll += delegate { if (!rendering) Run(() => { preview.SeekNormalized(trkAnimationTimeline.Value / 10000.0); RefreshTimeline(); pnlViewport.Invalidate(); }); };
            nudAnimationSpeed.Minimum = .05m; nudAnimationSpeed.Maximum = 10; nudAnimationSpeed.DecimalPlaces = 2; nudAnimationSpeed.Value = 1; nudAnimationSpeed.ValueChanged += delegate { if (preview != null) preview.SetPlaybackSpeed((double)nudAnimationSpeed.Value); };
            chkLoopAnimation.CheckedChanged += delegate { if (preview != null) preview.SetLoop(chkLoopAnimation.Checked); };
            tmrAnimation.Interval = 33; tmrAnimation.Tick += delegate { if (preview == null) return; double elapsed = animationClock.Elapsed.TotalSeconds; animationClock.Restart(); Run(() => { preview.Update(elapsed); RefreshTimeline(); pnlViewport.Invalidate(); if (!preview.Animation.IsPlaying) tmrAnimation.Stop(); }); };
            Wire(AddAnimation, mnuAnimationAdd); Wire(ImportAnimation, mnuAnimationImport); Wire(ExportAnimation, mnuAnimationExport); Wire(RemoveAnimation, mnuAnimationRemove); Wire(() => { tabDiagnostics.SelectedTab = tpgControllers; }, mnuAnimationControllers);
            mnuAnimation.DropDownItems.Add("Edit animation source…", null, (sender, e) => Run(EditAnimationSource));
            mnuAnimation.DropDownItems.Add("Show rest pose", null, (sender, e) => Run(() => { tmrAnimation.Stop(); preview.Animation.ClearClip(); RefreshTimeline(); pnlViewport.Invalidate(); }));
        }
        private void RefreshAnimations()
        {
            tmrAnimation.Stop(); lvwAnimations.Items.Clear(); for (int i = 0; i < model.AnimationCount; i++) { var clip = model.Animations[i]; int events = 0; if (Document != null) { string[] names = Document.ReadSource().AnimationNames; int source = Array.FindIndex(names, name => String.Equals(name, clip.Name, StringComparison.OrdinalIgnoreCase)); if (source >= 0) events = Regex.Matches(Document.ReadSource().GetAnimationSource(source), @"(?im)^\s*event\s").Count; } lvwAnimations.Items.Add(new ListViewItem(new[] { clip.Name, F(clip.Length), F(clip.TransitionTime), events.ToString() }) { Tag = i }); }
            preview.Animation.ClearClip(); preview.SetPlaybackSpeed((double)nudAnimationSpeed.Value); preview.SetLoop(chkLoopAnimation.Checked);
            foreach (var item in new[] { tsbPlay, tsbPause, tsbStop, tsbFirstFrame, tsbPreviousFrame, tsbNextFrame, tsbLastFrame }) item.Enabled = model.AnimationCount > 0; trkAnimationTimeline.Enabled = model.AnimationCount > 0; RefreshTimeline();
        }
        private void RefreshTimeline()
        { if (preview == null) return; bool old = rendering; rendering = true; try { trkAnimationTimeline.Value = (int)Math.Max(0, Math.Min(10000, preview.Animation.NormalizedPosition * 10000)); lblAnimationTime.Text = preview.Animation.Position.ToString("0.000") + " / " + preview.Animation.Duration.ToString("0.000") + " s"; } finally { rendering = old; } }
        private void Seek(double time) { preview.Seek(Math.Max(0, Math.Min(preview.Animation.Duration, time))); RefreshTimeline(); pnlViewport.Invalidate(); }
        private int SelectedAnimationSource()
        { if (Document == null || preview.Animation.CurrentClip == null) throw new InvalidOperationException("Select a local source animation."); string name = preview.Animation.CurrentClip.Name; int index = Array.FindIndex(Document.ReadSource().AnimationNames, item => String.Equals(item, name, StringComparison.OrdinalIgnoreCase)); if (index < 0) throw new InvalidOperationException("This animation is not stored in the current source."); return index; }
        private void AddAnimation()
        { RequireWritable(); string name = RequestText("New animation name", "newanimation"); if (name == null) return; ModelSourceEdit.Identifier(name); var root = model.Nodes[model.GetRootIndices()[0]]; Edit(draft => draft.AddAnimation("newanim " + name + " " + model.Name + "\r\n  length 1\r\n  transtime 0.25\r\n  animroot " + root.Name + "\r\n  node " + root.NodeType + " " + root.Name + "\r\n    parent NULL\r\n  endnode\r\ndoneanim " + name + " " + model.Name + "\r\n")); Log("Created local animation. Edit animation source to add controllers and events."); }
        private void EditAnimationSource() { RequireWritable(); int index = SelectedAnimationSource(); string value = RequestSource("Animation source — retains all events and controller types", Document.ReadSource().GetAnimationSource(index)); if (value != null) Edit(draft => draft.SetAnimationSource(index, value)); }
        private void RemoveAnimation() { RequireWritable(); int index = SelectedAnimationSource(); if (ConfirmAction("Remove the selected local animation, including its events and controllers?")) Edit(draft => draft.RemoveAnimation(index)); }
        private void ImportAnimation()
        { RequireWritable(); ofdAnimation.Filter = "ASCII model/animation source|*.ascii;*.mdl;*.txt"; if (ofdAnimation.ShowDialog(this) != DialogResult.OK) return; var source = new ModelSourceEdit(File.ReadAllText(ofdAnimation.FileName)); if (source.AnimationNames.Length == 0) throw new InvalidDataException("No local animation blocks were found."); Edit(draft => { for (int i = 0; i < source.AnimationNames.Length; i++) draft.AddAnimation(source.GetAnimationSource(i)); }); }
        private void ExportAnimation() { int index = SelectedAnimationSource(); sfdExportModel.Filter = "ASCII animation block|*.ascii"; sfdExportModel.FileName = Document.ReadSource().AnimationNames[index] + ".ascii"; if (sfdExportModel.ShowDialog(this) == DialogResult.OK) WriteText(sfdExportModel.FileName, Document.ReadSource().GetAnimationSource(index)); }
    }
}
