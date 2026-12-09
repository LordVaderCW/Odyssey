// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Linq;
using Odyssey.Classes.Systems.ScriptSystem;
using OdysseyDesktop.Services;
namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyScriptEditorForm
    {
        private void ApplyEditorPreferences()
        {
            var p = session.CurrentPreferences; chkLineNumbers.Checked = p.ShowLineNumbers; chkWordWrap.Checked = p.EnableWordWrap;
            var font = DesktopPreferences.ReadFont(p.EditorFont,rtbSourceCode.Font); rtbSourceCode.Font = font; Disposed += delegate { font.Dispose(); };
            rtbSourceCode.SelectionTabs = Enumerable.Range(1,32).Select(i => i*p.EditorTabSize*System.Windows.Forms.TextRenderer.MeasureText(" ",font).Width).ToArray();
            chkOptimise.Checked = p.EnableCompilerOptimisation; chkDebugInformation.Checked = p.GenerateDebugInformation; chkWarningsAsErrors.Checked = p.TreatWarningsAsErrors;
            if (active != null && active.Placeholder && p.CompilerTarget >= 0) { active.Game = p.CompilerTarget; active.Source.Editor.KotorVersionIndex = p.CompilerTarget; }
        }
        private void ColourSource()
        {
            if (session == null || !session.CurrentPreferences.EnableSyntaxHighlighting || rtbSourceCode.TextLength > 262144) return;
            int start = rtbSourceCode.SelectionStart,length = rtbSourceCode.SelectionLength; bool before = rendering; rendering = true;
            try { rtbSourceCode.SelectAll(); rtbSourceCode.SelectionColor = rtbSourceCode.ForeColor; foreach (var span in ScriptSyntax.Inspect(rtbSourceCode.Text)) { rtbSourceCode.Select(span.Start,span.Length); rtbSourceCode.SelectionColor = span.Kind == "Comment" ? Color.ForestGreen : span.Kind == "String" ? Color.Maroon : Color.Blue; } rtbSourceCode.Select(start,length); }
            finally { rendering = before; }
        }
    }
}
