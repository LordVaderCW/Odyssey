// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyToolsOptionsForm
    {
        private System.ComponentModel.IContainer components;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            categories = new System.Windows.Forms.ListBox { Dock = System.Windows.Forms.DockStyle.Left,Width = 165,IntegralHeight = false };
            properties = new System.Windows.Forms.PropertyGrid { Dock = System.Windows.Forms.DockStyle.Fill,ToolbarVisible = false,PropertySort = System.Windows.Forms.PropertySort.Categorized,HelpVisible = true };
            description = new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Top,Height = 72,Padding = new System.Windows.Forms.Padding(12),Text = "Preferences apply to Odyssey Desktop. New document and compiler defaults are used when their windows next open. Game paths and per-installation write protection remain in Game Configuration." };
            status = new System.Windows.Forms.Label { Dock = System.Windows.Forms.DockStyle.Bottom,Height = 46,Padding = new System.Windows.Forms.Padding(8),AutoEllipsis = true };
            var footer = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Bottom,Height = 82,Padding = new System.Windows.Forms.Padding(6),WrapContents = true };
            btnImport = MakeButton("Import XML"); btnExport = MakeButton("Export XML"); btnDefaults = MakeButton("Defaults"); btnReload = MakeButton("Reload"); btnBrowse = MakeButton("Browse path"); btnFont = MakeButton("Choose font"); btnCache = MakeButton("Clear cache"); btnInspect = MakeButton("SDK diagnostics"); btnApply = MakeButton("Apply"); btnOK = MakeButton("OK"); btnCancel = MakeButton("Cancel");
            footer.Controls.AddRange(new System.Windows.Forms.Control[] { btnImport,btnExport,btnDefaults,btnReload,btnBrowse,btnFont,btnCache,btnInspect,btnApply,btnOK,btnCancel });
            var palettePanel = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Bottom,Height = 40,Padding = new System.Windows.Forms.Padding(6) };
            cboRole = new System.Windows.Forms.ComboBox { DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,Width = 150 }; cboColor = new System.Windows.Forms.ComboBox { DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,Width = 150 };
            palettePanel.Controls.Add(new System.Windows.Forms.Label { Text = "Terminal XML colours",AutoSize = true,Margin = new System.Windows.Forms.Padding(4,6,4,0) }); palettePanel.Controls.Add(cboRole); palettePanel.Controls.Add(cboColor);
            Controls.Add(properties); Controls.Add(categories); Controls.Add(palettePanel); Controls.Add(description); Controls.Add(status); Controls.Add(footer);
            Text = "Odyssey Desktop Options"; Name = "OdysseyToolsOptionsForm"; ClientSize = new System.Drawing.Size(960,690); MinimumSize = new System.Drawing.Size(900,650); StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            AcceptButton = btnOK; CancelButton = btnCancel;
        }
        private static System.Windows.Forms.Button MakeButton(string text) { return new System.Windows.Forms.Button { Text = text,AutoSize = true,Height = 28 }; }
        private System.Windows.Forms.ListBox categories;
        private System.Windows.Forms.PropertyGrid properties;
        private System.Windows.Forms.Label description,status;
        private System.Windows.Forms.ComboBox cboRole,cboColor;
        private System.Windows.Forms.Button btnImport,btnExport,btnDefaults,btnReload,btnBrowse,btnFont,btnCache,btnInspect,btnApply,btnOK,btnCancel;
    }
}
