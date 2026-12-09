// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
namespace OdysseyDesktop.Forms.ToolsMenu
{
    partial class OdysseyDeveloperTerminalForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.ToolStrip tlsTerminal;
        private System.Windows.Forms.ToolStripButton tsbRefreshConnections,tsbResetSession,tsbClearOutput,tsbCopyOutput,tsbSaveOutput,tsbClearHistory,tsbReloadTheme,tsbHelp;
        private System.Windows.Forms.ComboBox cboSession,cboProcess;
        private System.Windows.Forms.CheckBox chkSyncGame;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.TextBox txtCommand;
        private System.Windows.Forms.Button btnExecute,btnStopWaiting;
        private System.Windows.Forms.StatusStrip stsTerminal;
        private System.Windows.Forms.ToolStripStatusLabel stlStatus,stlProcess;
        private System.Windows.Forms.Label lblContext;
        private System.Windows.Forms.SaveFileDialog sfdOutput;
        private System.Windows.Forms.ToolTip toolTip;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlsTerminal = new System.Windows.Forms.ToolStrip();
            tsbRefreshConnections = new System.Windows.Forms.ToolStripButton("Refresh PIDs"); tsbResetSession = new System.Windows.Forms.ToolStripButton("Reset owned session"); tsbClearOutput = new System.Windows.Forms.ToolStripButton("Clear output"); tsbCopyOutput = new System.Windows.Forms.ToolStripButton("Copy output"); tsbSaveOutput = new System.Windows.Forms.ToolStripButton("Save output..."); tsbClearHistory = new System.Windows.Forms.ToolStripButton("Clear history"); tsbReloadTheme = new System.Windows.Forms.ToolStripButton("Reload XML colours"); tsbHelp = new System.Windows.Forms.ToolStripButton("Help");
            tlsTerminal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsbRefreshConnections,tsbResetSession,new System.Windows.Forms.ToolStripSeparator(),tsbClearOutput,tsbCopyOutput,tsbSaveOutput,tsbClearHistory,new System.Windows.Forms.ToolStripSeparator(),tsbReloadTheme,tsbHelp });
            cboSession = new System.Windows.Forms.ComboBox { Name = "cboSession",DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,Dock = System.Windows.Forms.DockStyle.Fill }; cboSession.Items.AddRange(new object[] { "Desktop-owned terminal","Existing terminal PID" });
            cboProcess = new System.Windows.Forms.ComboBox { Name = "cboProcess",DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,Dock = System.Windows.Forms.DockStyle.Fill };
            chkSyncGame = new System.Windows.Forms.CheckBox { Name = "chkSyncGame",Text = "Sync desktop game to owned session",Checked = true,Dock = System.Windows.Forms.DockStyle.Fill,AutoSize = true };
            var connection = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top,Height = 38,ColumnCount = 4,Padding = new System.Windows.Forms.Padding(8,5,8,5) };
            connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,220)); connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,36)); connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,120)); connection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,100));
            connection.Controls.Add(cboSession,0,0); connection.Controls.Add(new System.Windows.Forms.Label { Text = "PID:",Dock = System.Windows.Forms.DockStyle.Fill,TextAlign = System.Drawing.ContentAlignment.MiddleRight },1,0); connection.Controls.Add(cboProcess,2,0); connection.Controls.Add(chkSyncGame,3,0);
            lblContext = new System.Windows.Forms.Label { Name = "lblContext",Dock = System.Windows.Forms.DockStyle.Top,Height = 32,Padding = new System.Windows.Forms.Padding(10,4,10,4),AutoEllipsis = true };
            rtbOutput = new System.Windows.Forms.RichTextBox { Name = "rtbOutput",Dock = System.Windows.Forms.DockStyle.Fill,ReadOnly = true,DetectUrls = false,WordWrap = false,HideSelection = false,Font = new System.Drawing.Font("Consolas",10),BackColor = System.Drawing.Color.Black,ForeColor = System.Drawing.Color.Silver };
            txtCommand = new System.Windows.Forms.TextBox { Name = "txtCommand",Dock = System.Windows.Forms.DockStyle.Fill,MaxLength = 32768,Font = new System.Drawing.Font("Consolas",10) };
            btnExecute = new System.Windows.Forms.Button { Name = "btnExecute",Text = "Execute",Dock = System.Windows.Forms.DockStyle.Fill }; btnStopWaiting = new System.Windows.Forms.Button { Name = "btnStopWaiting",Text = "Stop waiting",Dock = System.Windows.Forms.DockStyle.Fill };
            var input = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Bottom,Height = 42,ColumnCount = 4,Padding = new System.Windows.Forms.Padding(8,5,8,5) };
            input.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,80)); input.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent,100)); input.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,100)); input.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute,110));
            input.Controls.Add(new System.Windows.Forms.Label { Text = "odyssey>",Dock = System.Windows.Forms.DockStyle.Fill,TextAlign = System.Drawing.ContentAlignment.MiddleLeft },0,0); input.Controls.Add(txtCommand,1,0); input.Controls.Add(btnExecute,2,0); input.Controls.Add(btnStopWaiting,3,0);
            stsTerminal = new System.Windows.Forms.StatusStrip(); stlStatus = new System.Windows.Forms.ToolStripStatusLabel("Ready") { Spring = true,TextAlign = System.Drawing.ContentAlignment.MiddleLeft }; stlProcess = new System.Windows.Forms.ToolStripStatusLabel("PID: not started"); stsTerminal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { stlStatus,stlProcess });
            sfdOutput = new System.Windows.Forms.SaveFileDialog { Filter = "Text output (*.txt)|*.txt",DefaultExt = "txt",FileName = "terminal-output.txt" }; components.Add(sfdOutput); toolTip = new System.Windows.Forms.ToolTip(components);
            SuspendLayout(); Controls.Add(rtbOutput); Controls.Add(lblContext); Controls.Add(connection); Controls.Add(tlsTerminal); Controls.Add(input); Controls.Add(stsTerminal); AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; ClientSize = new System.Drawing.Size(1050,680); MinimumSize = new System.Drawing.Size(850,480); StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; Text = "Odyssey Desktop - Developer Terminal"; ResumeLayout(false); PerformLayout();
        }
    }
}
