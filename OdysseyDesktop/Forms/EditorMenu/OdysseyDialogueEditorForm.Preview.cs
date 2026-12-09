// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyDialogueEditorForm
    {
        private readonly clsDialogueAnimationEditor animationCatalogue = new clsDialogueAnimationEditor();
        private DialoguePreview preview;
        private SoundResourceIndex soundIndex;
        private CancellationTokenSource audioCancellation;
        private readonly WindowsAudioPlaybackBackend audio = new WindowsAudioPlaybackBackend();
        private readonly System.Windows.Forms.Timer audioTimer = new System.Windows.Forms.Timer { Interval = 150 };
        private clsSoundResource loadedAudio;
        private void InitializeAnimations()
        {
            Wire(() => EditAnimation(true), tsbAddAnimation); Wire(() => EditAnimation(false), tsbEditAnimation);
            Wire(() => { RequireNode(); int index = SelectedAnimation(); var node = SelectedNode; Edit("Remove animation", g => { DialogueGraph.List(g, node.Structure, "AnimList").structIndices.RemoveAt(index); g.RebuildListRegistry(); }); }, tsbRemoveAnimation);
            Wire(() => MoveAnimation(-1), tsbAnimationMoveUp); Wire(() => MoveAnimation(1), tsbAnimationMoveDown);
            lvwAnimations.SelectedIndexChanged += delegate { if (!rendering) { LoadAnimationProperties(); UpdateState(); } };
            lvwAnimations.DoubleClick += delegate { Run(() => EditAnimation(false)); };
        }
        private int SelectedAnimation() { if (lvwAnimations.SelectedItems.Count != 1) throw new InvalidOperationException("Select one animation first."); return (int)lvwAnimations.SelectedItems[0].Tag; }
        private void LoadAnimations()
        {
            lvwAnimations.Items.Clear(); prgAnimationProperties.SelectedObject = null; var node = SelectedNode; if (node == null) return; var list = DialogueGraph.List(Document.Model, node.Structure, "AnimList");
            for (int i = 0; i < list.structIndices.Count; i++) { int structure = Convert.ToInt32(list.structIndices[i]), id; string number = DialogueGraph.Get(Document.Model, structure, "Animation", "0"), name = "Unknown"; if (Int32.TryParse(number, out id)) name = animationCatalogue.GetAnimationName(id); lvwAnimations.Items.Add(new ListViewItem(new[] { i.ToString(), DialogueGraph.Get(Document.Model, structure, "Participant", ""), number, name }) { Tag = i }); }
        }
        private void LoadAnimationProperties()
        { var node = SelectedNode; if (node == null || lvwAnimations.SelectedItems.Count != 1) { prgAnimationProperties.SelectedObject = null; return; } int index = SelectedAnimation(); int structure = Convert.ToInt32(DialogueGraph.List(Document.Model, node.Structure, "AnimList").structIndices[index]); prgAnimationProperties.SelectedObject = PropertyView(structure, null); }
        private void EditAnimation(bool add)
        {
            RequireNode(); CommitPending(); var node = SelectedNode; int index = add ? -1 : SelectedAnimation(); var list = DialogueGraph.List(Document.Model, node.Structure, "AnimList"); int structure = index < 0 ? -1 : Convert.ToInt32(list.structIndices[index]);
            string participant = RequestText("Animation participant tag (blank uses the speaker)", structure < 0 ? "" : DialogueGraph.Get(Document.Model, structure, "Participant", "")); if (participant == null) return;
            string number = RequestText("Animation ID (0–65535)", structure < 0 ? "0" : DialogueGraph.Get(Document.Model, structure, "Animation", "0")); if (number == null) return; ushort id = UInt16.Parse(number, CultureInfo.InvariantCulture);
            Edit(add ? "Add animation" : "Edit animation", g => { int target = structure; if (add) { target = g.AddStructure(new GFF_Struct(0, 0)); DialogueGraph.List(g, node.Structure, "AnimList", true).structIndices.Add(target); } DialogueGraph.Set(g, target, "Participant", GFFField.GFF_CExoString, participant); DialogueGraph.Set(g, target, "Animation", GFFField.GFF_word, id.ToString(CultureInfo.InvariantCulture)); g.RebuildListRegistry(); });
        }
        private void MoveAnimation(int direction)
        { RequireNode(); int index = SelectedAnimation(); var node = SelectedNode; Edit("Move animation", g => { var list = DialogueGraph.List(g, node.Structure, "AnimList").structIndices; int target = index + direction; if (target < 0 || target >= list.Count) throw new InvalidOperationException("This animation is already at that end of the list."); object value = list[index]; list.RemoveAt(index); list.Insert(target, value); g.RebuildListRegistry(); }); }
        private void InitializePreview()
        {
            Wire(StartPreview, tsbPreview, tsbStartPreview, tsbRestartPreview); Wire(ChoosePreview, tsbSelectReply); Wire(StopPreview, tsbStopPreview);
            tsbSelectReply.Text = "Choose Link"; colPreviewReplyText.Text = "Next line (conditions not evaluated)"; lvwPreviewReplies.DoubleClick += delegate { Run(ChoosePreview); };
        }
        private void StartPreview() { CommitPending(); preview = new DialoguePreview(Document.Model); tabDiagnostics.SelectedTab = tpgPreview; RenderPreview(); }
        private void ChoosePreview() { if (preview == null || lvwPreviewReplies.SelectedIndices.Count == 0) return; preview.Choose(lvwPreviewReplies.SelectedIndices[0]); RenderPreview(); }
        private void StopPreview() { preview = null; lvwPreviewReplies.Items.Clear(); rtbPreviewText.Text = "Start a manual conversation preview. Scripts and conditions are not executed."; }
        private void RenderPreview()
        {
            rtbPreviewText.Text = "Manual preview — conditions and action scripts are not executed.\n\n" + (preview.Current == null ? "Choose a starting link." : preview.Current + "\n" + DialogueGraph.DisplayText(preview.Model, preview.Current, language, gender, talkTable));
            lvwPreviewReplies.Items.Clear(); foreach (var link in preview.Choices) { var target = DialogueGraph.Node(preview.Model, link.TargetIsEntry, link.TargetIndex); string condition = DialogueGraph.Get(preview.Model, link.Structure, "Active", ""); string condition2 = DialogueGraph.Get(preview.Model, link.Structure, "Active2", ""); lvwPreviewReplies.Items.Add(new ListViewItem(new[] { link.Index.ToString(), target + ": " + OneLine(DialogueGraph.DisplayText(preview.Model, target, language, gender, talkTable)) + (condition.Length + condition2.Length == 0 ? "" : " [conditional]") })); }
            if (preview.Choices.Count == 0) rtbPreviewText.AppendText("\n\nEnd of this branch.");
        }
        private void InitializeAudio()
        {
            btnBrowseVoiceOver.Click += delegate { BrowseAudio(txtVoiceOver); }; btnBrowseSound.Click += delegate { BrowseAudio(txtSound); };
            btnPlayAudio.Click += delegate { Run(() => { ResolveAudio(); audio.Play(loadedAudio); audioTimer.Start(); UpdateAudio(); }); };
            btnPauseAudio.Click += delegate { Run(() => { if (audio.IsPaused) audio.Resume(); else audio.Pause(); UpdateAudio(); }); }; btnStopAudio.Click += delegate { Run(StopAudio); };
            btnOpenAudioLocation.Click += delegate { Run(() => { ResolveAudio(); Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + loadedAudio.SourcePath + "\"") { UseShellExecute = true }); }); };
            trkAudioPosition.Minimum = 0; trkAudioPosition.Maximum = 1000; trkAudioPosition.Scroll += delegate { Run(() => { if (audio.HasAudio) audio.PositionMilliseconds = audio.DurationMilliseconds * trkAudioPosition.Value / 1000; UpdateAudio(); }); };
            audioTimer.Tick += delegate { try { audio.Update(); UpdateAudio(); } catch (Exception error) { audioTimer.Stop(); Report(error); } };
        }
        private void BrowseAudio(TextBox field)
        { Run(() => { RequireNode(); if (ofdAudio.ShowDialog(this) != DialogResult.OK) return; var resource = clsSoundResource.FromFile(ofdAudio.FileName); clsDialogTlkEditor.ValidateSoundResRef(resource.ResRef); StopAudio(); field.Text = resource.ResRef; loadedAudio = resource; lblAudioStatus.Text = resource.SourcePath; rtbOutput.AppendText("Previewing external audio. Include the file in the mod separately; dialogue stores its ResRef only.\r\n"); }); }
        private async void StartAudioIndex()
        {
            if (audioCancellation != null) audioCancellation.Cancel(); soundIndex = null; StopAudio(); if (session == null || Document == null || IsDisposed) return;
            var cancellation = new CancellationTokenSource(); audioCancellation = cancellation;
            var game = Document.Model.GameVersionIndex < 0 ? null : session.App.GetGame(Document.Model.GameVersionIndex); var directories = new List<string>();
            if (!String.IsNullOrEmpty(Document.SourcePath)) directories.Add(Path.GetDirectoryName(Document.SourcePath));
            if (session.Project != null && (session.Project.ProjectKotorVersionIndex < 0 || session.Project.ProjectKotorVersionIndex == Document.Model.GameVersionIndex)) { string manifest = session.Project.Project.ModManifestPath; directories.Add(String.IsNullOrWhiteSpace(manifest) ? session.Project.ProjectDirectory : Path.GetDirectoryName(Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory, manifest)))); }
            if (game != null) directories.RemoveAll(path => String.Equals(Path.GetFullPath(path).TrimEnd('\\'), game.DirectoryPath.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase));
            lblAudioStatus.Text = "Indexing audio locations...";
            try { var index = await Task.Run(() => SoundResourceIndex.Load(game, directories, cancellation.Token), cancellation.Token); if (IsDisposed || cancellation.IsCancellationRequested) return; soundIndex = index; lblAudioStatus.Text = index.Count + " audio names indexed."; foreach (string problem in index.Problems) rtbOutput.AppendText("Audio index: " + problem + "\r\n"); }
            catch (OperationCanceledException) { } catch (Exception error) { if (!IsDisposed && !cancellation.IsCancellationRequested) Report(error); }
            finally { if (audioCancellation == cancellation) audioCancellation = null; cancellation.Dispose(); }
        }
        private void ResolveAudio()
        {
            RequireNode(); if (loadedAudio != null && (loadedAudio.ResRef.Equals(txtVoiceOver.Text.Trim(), StringComparison.OrdinalIgnoreCase) || loadedAudio.ResRef.Equals(txtSound.Text.Trim(), StringComparison.OrdinalIgnoreCase))) return;
            string name = txtVoiceOver.Text.Trim(); if (name.Length == 0) name = txtSound.Text.Trim(); if (name.Length == 0) throw new InvalidOperationException("This node has no voice-over or sound reference.");
            if (soundIndex == null) throw new InvalidOperationException("Audio locations are still being indexed. Configure the target game or browse to a sound file."); StopAudio(); loadedAudio = soundIndex.Resolve(name); lblAudioStatus.Text = loadedAudio.SourcePath;
        }
        private void StopAudio() { audioTimer.Stop(); audio.Stop(); loadedAudio = null; trkAudioPosition.Value = 0; lblAudioPosition.Text = "00:00.000 / 00:00.000"; lblAudioStatus.Text = "No audio resource loaded."; btnPauseAudio.Text = "Pause"; }
        private void UpdateAudio() { long position = audio.PositionMilliseconds, duration = audio.DurationMilliseconds; trkAudioPosition.Value = duration == 0 ? 0 : (int)Math.Max(0, Math.Min(1000, position * 1000 / duration)); lblAudioPosition.Text = TimeSpan.FromMilliseconds(position).ToString(@"mm\:ss\.fff") + " / " + TimeSpan.FromMilliseconds(duration).ToString(@"mm\:ss\.fff"); btnPauseAudio.Text = audio.IsPaused ? "Resume" : "Pause"; }
        private void DisposeAudio() { if (audioCancellation != null) audioCancellation.Cancel(); audioTimer.Dispose(); audio.Dispose(); }
    }
}
