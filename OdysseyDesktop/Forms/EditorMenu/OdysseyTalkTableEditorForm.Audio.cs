// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.SoundSystem.Playback;
using Odyssey.Classes.Systems.SoundSystem.Resources;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyTalkTableEditorForm
    {
        private SoundResourceIndex soundIndex;
        private CancellationTokenSource soundCancellation, referenceCancellation;
        private readonly WindowsAudioPlaybackBackend audio = new WindowsAudioPlaybackBackend();
        private readonly System.Windows.Forms.Timer audioTimer = new System.Windows.Forms.Timer { Interval = 150 };
        private clsSoundResource loadedAudio;
        private void InitializeAudio()
        {
            btnResolveAudio.Click += delegate { Run(ResolveAudio); };
            btnPlayAudio.Click += delegate { Run(PlayAudio); }; Wire(PlayAudio, mnuEntryPlayAudio);
            btnPauseAudio.Click += delegate { Run(() => { if (audio.IsPaused) audio.Resume(); else audio.Pause(); UpdateAudio(); }); };
            btnStopAudio.Click += delegate { Run(StopAudio); };
            btnCalculateDuration.Click += delegate { Run(() => { RequireEntry(); if (loadedAudio == null) ResolveAudio(); if (!audio.HasAudio) audio.Load(loadedAudio); txtSoundLength.Text = (audio.DurationMilliseconds / 1000f).ToString("R", System.Globalization.CultureInfo.InvariantCulture); }); };
            btnBrowseSound.Click += delegate { Run(() => { RequireEntry(); if (ofdAudio.ShowDialog(this) != DialogResult.OK) return; StopAudio(); var resource = clsSoundResource.FromFile(ofdAudio.FileName); Odyssey.Classes.Systems.Editor.Dialogue.clsDialogTlkEditor.ValidateSoundResRef(resource.ResRef); txtSoundResRef.Text = resource.ResRef; loadedAudio = resource; lblAudioStatus.Text = resource.SourcePath; rtbOutput.AppendText("Previewing an external sound. Include this audio in the mod separately; the TLK stores only its ResRef.\r\n"); }); };
            trkAudioPosition.Minimum = 0; trkAudioPosition.Maximum = 1000;
            trkAudioPosition.Scroll += delegate { Run(() => { if (audio.HasAudio) audio.PositionMilliseconds = audio.DurationMilliseconds * trkAudioPosition.Value / 1000; UpdateAudio(); }); };
            audioTimer.Tick += delegate { try { audio.Update(); UpdateAudio(); } catch (Exception error) { audioTimer.Stop(); Report(error); } };
            mnuEntryFindReferences.Text = "Find GFF text references...";
            mnuEntryFindReferences.Click += async delegate { if (referenceCancellation != null) { referenceCancellation.Cancel(); return; } await FindReferencesAsync(); };
        }
        private async void StartSoundIndex()
        {
            if (soundCancellation != null) soundCancellation.Cancel(); if (referenceCancellation != null) referenceCancellation.Cancel();
            StopAudio(); soundIndex = null; if (session == null || Document == null || IsDisposed) return;
            var cancellation = new CancellationTokenSource(); soundCancellation = cancellation;
            var game = Document.GameIndex < 0 ? null : session.App.GetGame(Document.GameIndex);
            var directories = new List<string>();
            if (!String.IsNullOrEmpty(Document.SourcePath)) directories.Add(Path.GetDirectoryName(Document.SourcePath));
            if (session.Project != null && (session.Project.ProjectKotorVersionIndex < 0 || session.Project.ProjectKotorVersionIndex == Document.GameIndex))
            {
                string linked = session.Project.Project.ModManifestPath;
                directories.Add(String.IsNullOrWhiteSpace(linked) ? session.Project.ProjectDirectory : Path.GetDirectoryName(Path.GetFullPath(Path.Combine(session.Project.ProjectDirectory, linked))));
            }
            // Never treat every mod under Game/K1 or Game/K2 as installed audio for this table.
            if (game != null) directories.RemoveAll(path => String.Equals(Path.GetFullPath(path).TrimEnd('\\'), game.DirectoryPath.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase));
            lblAudioStatus.Text = "Indexing audio locations...";
            try
            {
                var result = await Task.Run(() => SoundResourceIndex.Load(game, directories.Distinct(StringComparer.OrdinalIgnoreCase), cancellation.Token), cancellation.Token);
                if (IsDisposed || cancellation.IsCancellationRequested || soundCancellation != cancellation) return;
                soundIndex = result; lblAudioStatus.Text = result.Count + " audio names indexed.";
                foreach (string problem in result.Problems) rtbOutput.AppendText("Audio index: " + problem + "\r\n");
                if (cboEntryFilter.SelectedIndex == 7) ApplyFilterCore();
            }
            catch (OperationCanceledException) { }
            catch (Exception error) { if (!IsDisposed && !cancellation.IsCancellationRequested) Report(error); }
            finally { if (soundCancellation == cancellation) soundCancellation = null; cancellation.Dispose(); }
        }
        private void ResolveAudio()
        {
            RequireEntry(); string name = txtSoundResRef.Text.Trim(); if (name.Length == 0) throw new InvalidOperationException("This entry has no sound reference.");
            if (loadedAudio != null && String.Equals(loadedAudio.ResRef, name, StringComparison.OrdinalIgnoreCase)) return;
            if (soundIndex == null) throw new InvalidOperationException("Audio locations are still being indexed. Configure the target game or browse to an audio file.");
            StopAudio(); loadedAudio = soundIndex.Resolve(name); lblAudioStatus.Text = loadedAudio.SourcePath;
        }
        private void PlayAudio() { ResolveAudio(); audio.Play(loadedAudio); audioTimer.Start(); UpdateAudio(); }
        private void StopAudio()
        { audioTimer.Stop(); audio.Stop(); loadedAudio = null; lblAudioStatus.Text = "No audio resource loaded."; trkAudioPosition.Value = 0; lblAudioPosition.Text = "00:00.000 / 00:00.000"; btnPauseAudio.Text = "Pause"; }
        private void UpdateAudio()
        {
            long length = audio.DurationMilliseconds, position = audio.PositionMilliseconds;
            trkAudioPosition.Value = length <= 0 ? 0 : (int)Math.Max(0, Math.Min(1000, 1000 * position / length));
            lblAudioPosition.Text = TimeSpan.FromMilliseconds(position).ToString(@"mm\:ss\.fff") + " / " + TimeSpan.FromMilliseconds(length).ToString(@"mm\:ss\.fff");
            btnPauseAudio.Text = audio.IsPaused ? "Resume" : "Pause";
        }
        private async Task FindReferencesAsync()
        {
            CancellationTokenSource cancellation = null;
            try
            {
                RequireSession(); RequireEntry(); CommitPending(); if (Document.GameIndex < 0) throw new InvalidOperationException("Select K1 or K2 before searching resource references.");
                int stringRef = selected, gameIndex = Document.GameIndex; var game = session.App.GetGame(gameIndex); string workspace = session.App.Context.Mods.RootDirectory;
                cancellation = new CancellationTokenSource(); referenceCancellation = cancellation; var token = cancellation.Token;
                mnuEntryFindReferences.Text = "Cancel reference search"; stpEditorProgress.Style = ProgressBarStyle.Marquee; stpEditorProgress.Visible = true; stlStatus.Text = "Searching GFF localized text references to " + stringRef + "...";
                var results = await Task.Run(() => {
                    var browser = ResourceBrowser.Load(game, workspace, token); var found = new List<Tuple<ResourceOpenRequest, string>>(); var problems = new List<string>(browser.Problems);
                    foreach (var resource in browser.Resources.Where(r => ResourceDocuments.IsGff(r.Name)))
                    {
                        token.ThrowIfCancellationRequested();
                        try { var gff = new clsGFF(ResourceBrowser.Read(resource, session.App.Resources), gameIndex, false); foreach (var match in GffSearch.FindStringReference(gff, stringRef)) found.Add(Tuple.Create(new ResourceOpenRequest(resource, gameIndex, true), "Structure " + match.Structure + " / " + match.Label)); }
                        catch (Exception error) { if (error is OperationCanceledException) throw; problems.Add(resource.Name + ": " + error.Message); }
                    }
                    return Tuple.Create(found, problems);
                }, token);
                if (IsDisposed || token.IsCancellationRequested) return;
                lvwSearchResults.Items.Clear(); foreach (var found in results.Item1) lvwSearchResults.Items.Add(new ListViewItem(new[] { stringRef.ToString(), found.Item1.Resource.Name + " / " + found.Item2, found.Item1.Resource.Location }) { Tag = found.Item1 });
                tabDiagnostics.SelectedTab = tpgSearchResults; stlStatus.Text = results.Item1.Count + " GFF text references. Script and 2DA references were not scanned.";
                rtbOutput.AppendText("Reference search includes configured game resources and the selected game's SDK workspace. These are candidates, not proof that a mod is installed.\r\n");
                foreach (string problem in results.Item2) rtbOutput.AppendText("Reference search skipped: " + problem + "\r\n");
            }
            catch (OperationCanceledException) { if (!IsDisposed) stlStatus.Text = "Reference search cancelled."; }
            catch (Exception error) { if (!IsDisposed) Report(error); }
            finally { if (referenceCancellation == cancellation) referenceCancellation = null; if (cancellation != null) cancellation.Dispose(); if (!IsDisposed) { stpEditorProgress.Visible = false; stpEditorProgress.Style = ProgressBarStyle.Blocks; mnuEntryFindReferences.Text = "Find GFF text references..."; } }
        }
        private void DisposeAudio()
        { if (soundCancellation != null) soundCancellation.Cancel(); if (referenceCancellation != null) referenceCancellation.Cancel(); audioTimer.Dispose(); audio.Dispose(); }
    }
}
