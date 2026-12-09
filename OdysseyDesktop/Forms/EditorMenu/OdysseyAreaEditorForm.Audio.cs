// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.TwoDA;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.SoundSystem.Resources;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        private sealed class AudioChoice { internal int Id; internal string Label, Resource; public override string ToString() { return Id + " — " + Label; } }
        private readonly WindowsAudioPlaybackBackend audio = new WindowsAudioPlaybackBackend();
        private readonly System.Windows.Forms.Timer audioTimer = new System.Windows.Forms.Timer { Interval = 150 };
        private SoundResourceIndex soundIndex;
        private CancellationTokenSource soundCancellation;
        private ComboBox previewAudio;
        private void InitializeAudio()
        {
            BindField(cboAmbientSound, "AmbientSndDay", GFFField.GFF_int, "0", true); BindField(cboMusicDay, "MusicDay", GFFField.GFF_int, "0", true); BindField(cboMusicNight, "MusicNight", GFFField.GFF_int, "0", true); BindField(cboMusicBattle, "MusicBattle", GFFField.GFF_int, "0", true);
            foreach (var combo in new[] { cboAmbientSound, cboMusicDay, cboMusicNight, cboMusicBattle }) { combo.DropDownStyle = ComboBoxStyle.DropDownList; combo.Enter += delegate { previewAudio = combo; }; combo.SelectedIndexChanged += delegate { if (!rendering) previewAudio = combo; }; }
            previewAudio = cboMusicDay; btnPreviewAudio.Click += delegate { Run(PreviewAudio); }; btnStopAudio.Click += delegate { Run(StopAudio); };
            audioTimer.Tick += delegate { try { audio.Update(); } catch (Exception error) { StopAudio(); Report(error); } };
            ttpArea.SetToolTip(btnPreviewAudio, "Preview the last selected sound/music row using its Resource column. This does not change the area.");
            // The remaining sound levels, night ambience and delay stay available through the complete GIT properties editor.
            var settings = new ContextMenuStrip(components); settings.Items.Add("Edit all area audio properties...", null, delegate { Run(() => { CommitPending(); var git = Document.Resources.Find(Document.ResRef + ".git"); if (git == null) throw new InvalidOperationException("This area has no GIT yet. Choose an audio value and save first."); OpenAsset(git.Name); }); }); grpAudio.ContextMenuStrip = settings;
        }
        private void LoadAudioChoices()
        {
            bool old = rendering; rendering = true; try { foreach (var combo in new[] { cboAmbientSound, cboMusicDay, cboMusicNight, cboMusicBattle }) { combo.Items.Clear(); string name = combo == cboAmbientSound ? "ambientsound.2da" : "ambientmusic.2da"; var resource = Document.FindResource(name); if (resource == null) continue;
                    try { using (var table = TwoDaDocument.Load(resource.GetBytes(), name, Document.GameIndex, true)) { for (int i = 0; i < table.Editor.RowCount; i++) { int id; if (!Int32.TryParse(table.Editor.GetRowLabel(i), out id)) continue; DataRow row = table.Editor.Table.Rows[i]; string label = table.Editor.Table.Columns.Contains("label") ? Convert.ToString(row["label"]) : "Row " + id; string audioName = table.Editor.Table.Columns.Contains("resource") ? Convert.ToString(row["resource"]) : ""; combo.Items.Add(new AudioChoice { Id = id, Label = label, Resource = audioName == "****" ? "" : audioName }); } } } catch (Exception error) { Log(name + ": " + error.Message); }
                } } finally { rendering = old; }
        }
        private async void StartSoundIndex()
        {
            if (soundCancellation != null) soundCancellation.Cancel(); StopAudio(); soundIndex = null; if (session == null || Document == null || IsDisposed) return;
            var cancellation = new CancellationTokenSource(); soundCancellation = cancellation; var game = Document.GameIndex < 0 ? null : session.App.GetGame(Document.GameIndex); var paths = new List<string>(); if (!String.IsNullOrEmpty(Document.SourceDirectory)) paths.Add(Document.SourceDirectory);
            try { var result = await Task.Run(() => SoundResourceIndex.Load(game, paths, cancellation.Token), cancellation.Token); if (IsDisposed || cancellation.IsCancellationRequested || soundCancellation != cancellation) return; soundIndex = result; foreach (string problem in result.Problems) Log("Audio index: " + problem); }
            catch (OperationCanceledException) { } catch (Exception error) { if (!IsDisposed && !cancellation.IsCancellationRequested) Report(error); } finally { if (soundCancellation == cancellation) soundCancellation = null; cancellation.Dispose(); }
        }
        private void PreviewAudio()
        {
            var choice = previewAudio.SelectedItem as AudioChoice; if (choice == null || String.IsNullOrEmpty(choice.Resource)) throw new InvalidOperationException("This row has no resolved sound resource. Configure the selected game's ambientmusic/ambientsound table.");
            StopAudio(); var embedded = Document.Resources.Find(choice.Resource + ".wav") ?? Document.Resources.Find(choice.Resource + ".mp3");
            if (embedded != null) { audio.LoadBytes(embedded.GetBytes()); audio.Resume(); }
            else { if (soundIndex == null) throw new InvalidOperationException("Audio locations are still being indexed. Try again after game configuration finishes."); audio.Play(soundIndex.Resolve(choice.Resource)); }
            audioTimer.Start(); Log("Previewing " + choice.Resource + " from " + previewAudio.Name + ".");
        }
        private void StopAudio() { audioTimer.Stop(); audio.Stop(); }
        private void DisposeAudio() { if (soundCancellation != null) soundCancellation.Cancel(); audioTimer.Dispose(); audio.Dispose(); }
    }
}
