// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Diagnostics;
using Odyssey.Classes.Systems.Repositories;
using Odyssey.Classes.Systems.Resources;
using OdysseyIDE.Services;
namespace OdysseyIDE.Forms.HelpMenu
{
    public partial class OdysseyAboutOdysseyIDEForm : IDesktopSessionForm
    {
        private DesktopSession session;
        public SdkHostInformation Information { get; private set; }
        public string ContentRoot { get; set; } = AppDomain.CurrentDomain.BaseDirectory;
        public string LastError { get; private set; }
        public Action OpenDocumentation { get; set; }
        public Action<string> Launch { get; set; } = url => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        public Func<string> RequestInformationPath { get; set; }
        private void InitializeSdkForm()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            RequestInformationPath = () => sfdSystemInformation.ShowDialog(this) == DialogResult.OK ? sfdSystemInformation.FileName : null;
            lblApplicationDescription.Text = "Resource editors and tools connected to the Odyssey SDK";
            lblContributors.Text = "Recorded contributions and attributions (see complete notices)"; colContributorName.Text = "Recorded attribution"; colContributorRole.Text = "Source"; colContributorDescription.Text = "Recorded note"; lvwContributors.ShowItemToolTips = true;
            ttpAbout.SetToolTip(btnCopyInformation,"Copies the captured report, including local file paths and supplied licence/attribution text. Nothing is sent online."); ttpAbout.SetToolTip(btnSaveInformation,"Saves captured information as UTF-8 TXT or XML, with a backup when replacing an existing report.");
            btnRefreshSystemInformation.Click += delegate { Run(RefreshInformation); }; btnCopyInformation.Click += delegate { Run(() => { if (Information != null) { Clipboard.SetText(Information.Export("txt")); Status("Information copied, including local paths and supplied notices."); } }); };
            btnSaveInformation.Click += delegate { Run(() => { string path = RequestInformationPath(); if (path != null) { SaveInformation(path); Status("Information saved. Existing reports are backed up."); } }); }; btnClose.Click += delegate { Close(); };
            cboLicense.SelectedIndexChanged += delegate { ShowNotice(); }; lnkThirdPartyNotices.LinkClicked += delegate { ShowThirdPartyNotices(); };
            lvwContributors.DoubleClick += delegate { ShowThirdPartyNotices(); }; lnkViewContributors.LinkClicked += delegate { Run(() => Open(SdkProjectInfo.RepositoryUrl+"/graphs/contributors")); }; lnkRepository.LinkClicked += delegate { Run(() => Open(SdkProjectInfo.RepositoryUrl)); };
            lnkDocumentation.LinkClicked += delegate { Run(() => { if (OpenDocumentation != null) OpenDocumentation(); else if (session != null) { var form = new OdysseyDocumentationForm(); form.BindSession(session); form.Show(this); } }); };
            var brandIcon = SdkBranding.CreateIcon(); Icon = brandIcon;
            picApplicationLogo.Image = SdkBranding.CreateImage(OdysseyBrandAsset.Icon);
            picApplicationLogo.BorderStyle = BorderStyle.None; picApplicationLogo.BackColor = Color.White;
            var sdkLogo = new PictureBox { Name = "OdysseyIdeLogo", Image = SdkBranding.CreateImage(OdysseyBrandAsset.IdeLogo),
                SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(220,52), Location = new Point(pnlHeader.ClientSize.Width-236,12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right, AccessibleName = "Odyssey IDE" };
            pnlHeader.Controls.Add(sdkLogo);
            Disposed += delegate { var image = picApplicationLogo.Image; picApplicationLogo.Image = null; image?.Dispose();
                image = sdkLogo.Image; sdkLogo.Image = null; image?.Dispose(); brandIcon.Dispose(); };
            Shown += delegate { if (Information == null) Run(RefreshInformation); }; UpdateState();
        }
        public void BindSession(DesktopSession value) { session = value ?? throw new ArgumentNullException(nameof(value)); UpdateState(); }
        private void Run(Action action) { try { LastError = null; action(); } catch (Exception e) { LastError = e.Message; Status(e.Message); } }
        private void Open(string url) { Launch(GithubRepositoryClient.PublicUrl(url)); }
        private void Status(string message) { lblCopyright.Text = message; ttpAbout.SetToolTip(lblCopyright,message); }
        private void UpdateState() { btnCopyInformation.Enabled = Information != null; btnSaveInformation.Enabled = Information != null && session != null; lnkDocumentation.Enabled = session != null || OpenDocumentation != null; }
        public void RefreshInformation()
        {
            var captured = SdkHostInformation.Capture(typeof(OdysseyAboutOdysseyIDEForm).Assembly,ContentRoot,CancellationToken.None); Information = captured;
            Populate(lvwApplicationInformation,"Application"); Populate(lvwSDKInformation,"SDK"); Populate(lvwSystemInformation,"Runtime");
            lvwSDKComponents.Items.Clear(); foreach (var item in captured.Inspection.Capabilities) lvwSDKComponents.Items.Add(new ListViewItem(new[] { item.Name,item.Version,item.Status,item.Description }) { ToolTipText = item.Description }); lvwSDKComponents.ShowItemToolTips = true;
            lvwContributors.Items.Clear(); lvwContributors.Items.Add(new ListViewItem(new[] { captured.Value("SDK","Company"),"SDK assembly metadata",captured.Value("SDK","Copyright") })); foreach (var section in captured.Attributions) lvwContributors.Items.Add(new ListViewItem(new[] { section.Heading,"THIRD-PARTY-NOTICES.md",section.Text.Replace("\r","").Replace("\n"," ") }) { ToolTipText = section.Text });
            if (captured.Attributions.Count == 0) lvwContributors.Items.Add(new ListViewItem(new[] { "No attribution sections available","THIRD-PARTY-NOTICES.md",captured.Notices[1].Status }));
            string selection = (cboLicense.SelectedItem as SdkNoticeDocument)?.Name; cboLicense.Items.Clear(); cboLicense.Items.AddRange(captured.Notices.Cast<object>().ToArray()); cboLicense.SelectedIndex = Math.Max(0,captured.Notices.ToList().FindIndex(n => n.Name == selection));
            lblApplicationVersion.Text = "IDE "+typeof(OdysseyAboutOdysseyIDEForm).Assembly.GetName().Version.ToString(3)+" | "+captured.Value("Runtime","Process architecture"); lblPoweredBy.Text = "Odyssey SDK "+typeof(SdkBranding).Assembly.GetName().Version.ToString(3)+" | "+captured.Value("Application","Target framework");
            LastError = null; Status(captured.Value("Application","Copyright")+" | Captured "+captured.CapturedUtc.ToLocalTime().ToString("g")+(captured.Notices.Any(n => n.Status != "Loaded") ? " | Some notices unavailable; see Licensing." : "")); UpdateState();
        }
        private void Populate(ListView list,string group) { list.Items.Clear(); foreach (var row in Information.Rows.Where(r => r.Group == group)) list.Items.Add(new ListViewItem(new[] { row.Name,row.Value })); }
        private void ShowNotice() { var notice = cboLicense.SelectedItem as SdkNoticeDocument; rtbLicense.Text = notice == null ? "Select a supplied notice." : notice.Status == "Loaded" ? notice.Text : notice.Status+"\nSource: "+notice.Path+"\nNo licence or attribution has been inferred."; }
        public void ShowThirdPartyNotices() { tabAbout.SelectedTab = tpgLicensing; if (Information != null) cboLicense.SelectedItem = Information.Notices.First(n => n.Name == "THIRD-PARTY-NOTICES.md"); }
        public void SaveInformation(string path)
        {
            if (Information == null) throw new InvalidOperationException("Refresh information before exporting."); if (session == null) throw new InvalidOperationException("Bind the Desktop session before exporting."); string full = Path.GetFullPath(path); session.EnsureWritableOutput(full);
            var protectedPaths = Information.Notices.Select(n => n.Path).Concat(Information.Inspection.Assemblies.Select(a => a.Location)).Concat(new[] { session.SettingsPath,session.PreferencesPath,typeof(OdysseyAboutOdysseyIDEForm).Assembly.Location });
            if (protectedPaths.Where(p => !String.IsNullOrWhiteSpace(p)).Any(p => String.Equals(Path.GetFullPath(p),full,StringComparison.OrdinalIgnoreCase))) throw new IOException("Choose a report destination that does not replace a loaded assembly, settings or source notice.");
            byte[] data = new UTF8Encoding(false).GetBytes(Information.Export(Path.GetExtension(full))); ResourceFileWriter.Write(full,data,true,true);
        }
    }
}
