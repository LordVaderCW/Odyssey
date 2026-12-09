// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Services
{
    internal static class EditorDialogs
    {
        internal static GFFExoLocString LocalizedStrings(IWin32Window owner, GFFExoLocString source)
        {
            using (var form = new Form { Text = "Localized strings", ClientSize = new Size(760, 430), StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, ShowInTaskbar = false })
            {
                var help = new Label { Dock = DockStyle.Top, Height = 42, Text = "Edit language IDs, gender (0 male / 1 female) and text. Language IDs: 0–5 Western, 128 Korean, 129 Traditional Chinese, 130 Simplified Chinese, 131 Japanese.\r\nThe node's StringRef stays unchanged. Delete a row to remove that localization." };
                var grid = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = true, AllowUserToDeleteRows = true, RowHeadersWidth = 30 };
                grid.Columns.Add("Language", "Language ID"); grid.Columns.Add("Gender", "Gender"); grid.Columns.Add("Text", "Localized text (double-click for multiline editor)"); grid.Columns[0].FillWeight = grid.Columns[1].FillWeight = 15; grid.Columns[2].FillWeight = 70;
                foreach (GFFExoLocSubString item in source.subStringArr ?? new object[0]) grid.Rows.Add(item.StringID / 2, item.StringID & 1, item.value);
                grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex < 0 || e.ColumnIndex != 2 || grid.Rows[e.RowIndex].IsNewRow) return; string text = Prompt(form, "Localized text", Convert.ToString(grid.Rows[e.RowIndex].Cells[2].Value), true); if (text != null) grid.Rows[e.RowIndex].Cells[2].Value = text; };
                var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 38, FlowDirection = FlowDirection.RightToLeft };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel }; var ok = new Button { Text = "Apply" }; actions.Controls.Add(cancel); actions.Controls.Add(ok);
                GFFExoLocString result = null;
                ok.Click += delegate {
                    try
                    {
                        grid.EndEdit(); var strings = new List<object>(); var ids = new HashSet<int>();
                        foreach (DataGridViewRow row in grid.Rows) if (!row.IsNewRow)
                        { int language = Int32.Parse(Convert.ToString(row.Cells[0].Value), CultureInfo.InvariantCulture), gender = Int32.Parse(Convert.ToString(row.Cells[1].Value), CultureInfo.InvariantCulture); if (language < 0 || gender < 0 || gender > 1) throw new ArgumentException("Use a nonnegative language ID and gender 0 or 1."); int id = checked(language * 2 + gender); if (!ids.Add(id)) throw new ArgumentException("Each language/gender pair must be unique."); string text = Convert.ToString(row.Cells[2].Value); TalkTableEncoding.ForLanguage(language).GetByteCount(text); strings.Add(new GFFExoLocSubString { StringID = id, value = text }); }
                        result = new GFFExoLocString { StringRef = source.StringRef, subStringArr = strings.ToArray(), StringCount = strings.Count }; form.DialogResult = DialogResult.OK; form.Close();
                    }
                    catch (Exception error) { MessageBox.Show(form, error.Message, "Invalid localized string", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                };
                form.Controls.Add(grid); form.Controls.Add(help); form.Controls.Add(actions); form.CancelButton = cancel;
                return form.ShowDialog(owner) == DialogResult.OK ? result : null;
            }
        }
        internal static bool SaveAs(IWin32Window owner, DesktopSession session, SaveDocumentRequest request)
        {
            using (var dialog = new Forms.FileMenu.OdysseySaveAsDialogue())
            { dialog.BindSession(session); dialog.Configure(request); return dialog.ShowDialog(owner) == DialogResult.OK; }
        }
        internal static string Prompt(IWin32Window owner, string title, string initial, bool multiline = false)
        {
            using (var form = new Form { Text = title, ClientSize = new Size(470, 110), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false })
            {
                var label = new Label { Text = title, AutoSize = false, Location = new Point(12, 10), Size = new Size(446, 20) };
                var input = new TextBox { Text = initial ?? "", Location = new Point(12, 34), Width = 446 };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(300, 72) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(383, 72) };
                form.Controls.AddRange(new Control[] { label, input, ok, cancel }); form.AcceptButton = ok; form.CancelButton = cancel;
                if (multiline) { form.ClientSize = new Size(470, 310); input.Multiline = true; input.AcceptsReturn = true; input.AcceptsTab = true; input.ScrollBars = ScrollBars.Both; input.Height = 220; ok.Top = cancel.Top = 272; }
                form.Shown += delegate { input.Focus(); input.SelectAll(); };
                return form.ShowDialog(owner) == DialogResult.OK ? input.Text : null;
            }
        }
    }
}
