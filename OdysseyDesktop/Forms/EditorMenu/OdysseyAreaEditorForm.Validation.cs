// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Modules;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyAreaEditorForm
    {
        private readonly List<Tuple<string, string, string>> validation = new List<Tuple<string, string, string>>();
        private void ValidateArea()
        {
            CommitPending(); validation.Clear(); lvwDependencies.Items.Clear(); foreach (string error in Document.Validate()) validation.Add(Tuple.Create("Error", Document.ResRef, error));
            var dependencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase); foreach (var item in AreaInstances.Read(Document.ReadGit()).Where(item => item.Kind != AreaObjectKind.Camera && !String.IsNullOrEmpty(item.Template))) dependencies.Add(item.Template + "." + AreaInstances.TemplateExtension(item.Kind));
            var are = Document.ReadAre(); foreach (string field in AreaEvents) { string script = ModuleDocument.GetScalar(are, field, ""); if (script.Length > 0) dependencies.Add(script + ".ncs"); }
            var rooms = Document.ReadLayout().Rooms; foreach (string name in RoomNames()) { if (!rooms.Any(room => room.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) validation.Add(Tuple.Create("Warning", name, "ARE room metadata has no matching LYT placement.")); if (AreaDocument.RoomStructure(are, name) < 0) validation.Add(Tuple.Create("Warning", name, "LYT room has no matching ARE room metadata.")); foreach (string extension in new[] { ".mdl", ".mdx", ".wok" }) dependencies.Add(name + extension); }
            if (rooms.Count == 0) validation.Add(Tuple.Create("Warning", Document.ResRef, "No room layout is available. Supply the area's LYT and room models before testing in game."));
            var vis = Document.ReadVisibility(); foreach (string room in vis.Rooms) { if (!rooms.Any(value => value.Name.Equals(room, StringComparison.OrdinalIgnoreCase))) validation.Add(Tuple.Create("Warning", room, "VIS refers to a room absent from the LYT.")); foreach (string target in vis.VisibleFrom(room)) if (!rooms.Any(value => value.Name.Equals(target, StringComparison.OrdinalIgnoreCase))) validation.Add(Tuple.Create("Warning", target, "Visible room referenced by " + room + " is absent from the LYT.")); }
            foreach (string name in dependencies.OrderBy(name => name)) { bool buffered = Document.Resources.Find(name) != null, found = buffered || Document.FindResource(name) != null; lvwDependencies.Items.Add(new ListViewItem(new[] { name, buffered ? "Area buffer" : found ? "Selected game" : "Missing", "Explicit ARE/GIT/room reference" })); if (!found) validation.Add(Tuple.Create("Warning", name, "Referenced resource was not found in this buffer or the selected game.")); }
            foreach (string problem in geometryProblems) validation.Add(Tuple.Create("Warning", "Geometry", problem));
            validation.Add(Tuple.Create("Message", Document.ResRef, "Structural checks completed. Collision, script execution, combat and game stability require an in-game test.")); RefreshValidation(); tabDiagnostics.SelectedTab = tpgValidation;
        }
        private void RefreshValidation()
        {
            lvwValidation.Items.Clear(); foreach (var item in validation) if (item.Item1 == "Error" ? tsbShowErrors.Checked : item.Item1 == "Warning" ? tsbShowWarnings.Checked : tsbShowMessages.Checked) lvwValidation.Items.Add(new ListViewItem(new[] { item.Item1, item.Item2, item.Item3 }));
            stlErrors.Text = validation.Count(item => item.Item1 == "Error") + " errors"; stlWarnings.Text = validation.Count(item => item.Item1 == "Warning") + " warnings";
            tsbShowErrors.Text = "Errors (" + validation.Count(item => item.Item1 == "Error") + ")"; tsbShowWarnings.Text = "Warnings (" + validation.Count(item => item.Item1 == "Warning") + ")"; tsbShowMessages.Text = "Messages (" + validation.Count(item => item.Item1 == "Message") + ")";
        }
        private void InitializeAreaLayout()
        {
            ConfigureList(lvwValidation, "Severity", "Resource", "Explanation"); lvwValidation.Columns[2].Width = 660; ConfigureList(lvwDependencies, "Resource", "Resolution", "Reference");
            MinimumSize = new Size(1000, 700); tpgGeneral.AutoScroll = tpgEnvironment.AutoScroll = true;
            foreach (var page in new[] { tpgGeneral, tpgEnvironment }) page.AutoScrollMinSize = new Size(560, 620);
            Action arrange = () => { foreach (var group in new[] { grpIdentity, grpAreaSettings, grpAreaResources, grpEnvironment, grpLighting, grpAudio }) { group.Anchor = AnchorStyles.Top | AnchorStyles.Left; group.Width = Math.Max(540, group.Parent.ClientSize.Width - 28); } };
            tabArea.SelectedIndexChanged += delegate { arrange(); }; Resize += delegate { arrange(); }; Shown += delegate { arrange(); }; arrange();
        }
    }
}
