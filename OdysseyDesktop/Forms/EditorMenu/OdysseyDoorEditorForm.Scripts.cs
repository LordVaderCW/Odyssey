// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Archives;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Doors;
using Odyssey.Classes.Systems.Editor.Text;
using Odyssey.Classes.Systems.FileFormats;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyDoorEditorForm
    {
        public Func<IEnumerable<ArchiveResource>> ContextResources { get; set; }
        public Action<DoorInstanceReference> OpenInstanceArea { get; set; }
        public Action<string> OpenWorkingScript { get; set; }
        private void InitializeScriptsAndInstances()
        {
            dgvScripts.AllowUserToAddRows = dgvScripts.AllowUserToDeleteRows = false; colScriptEvent.ReadOnly = colScriptField.ReadOnly = colScriptStatus.ReadOnly = true;
            dgvScripts.CellValueChanged += delegate { if (!rendering) MarkPending(dgvScripts,EventArgs.Empty); };
            Wire(() => AssignScript(false),tsbAssignScript); Wire(() => AssignScript(true),tsbCreateScript); Wire(EditScript,tsbEditScript);
            Wire(() => { string field = SelectedScript(); if (field != null) Edit("Clear " + field,m => DoorEditing.Set(m,field,GFFField.GFF_CResRef,"")); },tsbClearScript); Wire(ValidateResource,tsbValidateScripts);
            OpenWorkingScript = path => { using (var editor = new OdysseyScriptEditorForm()) { editor.BindSession(session); editor.LoadFile(path,false,Game); editor.ShowDialog(this); } };
            btnOpenArea.Click += delegate { Run(OpenSelectedArea); }; lvwInstances.DoubleClick += delegate { Run(OpenSelectedArea); };
        }
        private void LoadScriptsAndInstances()
        {
            string active = SelectedScript(); dgvScripts.Rows.Clear(); foreach (string field in DoorEditing.ScriptFields) { string resref = DialogueGraph.Get(Document.Model,0,field,""); int row = dgvScripts.Rows.Add(EventName(field),field,resref,resref.Length == 0 ? "Unassigned" : "Validate to check compiled resource"); dgvScripts.Rows[row].Tag = field; if (field == active) dgvScripts.CurrentCell = dgvScripts.Rows[row].Cells[colScriptResRef.Index]; }
            lvwInstances.Items.Clear(); rtbTransitionInformation.Text = "Transitions belong to door placements in an area's GIT, not to this UTD template. This list scans the current container or this file's directory only. Open Area edits the placement and its destination. Other modules and script-created instances are not searched.";
            try { string name = Path.GetFileNameWithoutExtension(Document.ResourceName); foreach (var instance in DoorInstanceLookup.Find(name,InstanceResources(),Game)) lvwInstances.Items.Add(new ListViewItem(new[] { ContextResources == null ? "Local directory" : "Current container",Path.GetFileNameWithoutExtension(instance.ResourceName),instance.Tag,instance.LinkedModule + " / " + instance.LinkedTag + " (flags " + instance.LinkFlags + ")" }) { Tag = instance }); if (lvwInstances.Items.Count == 0) rtbTransitionInformation.AppendText("\r\nNo matching placements were found in the available context."); }
            catch (Exception error) { rtbTransitionInformation.AppendText("\r\nInstance lookup could not complete: " + error.Message); Report(error); }
        }
        private IEnumerable<KeyValuePair<string,byte[]>> InstanceResources()
        {
            if (ContextResources != null) { int count = 0; foreach (var resource in ContextResources().Where(r => r.Extension.Equals("git",StringComparison.OrdinalIgnoreCase))) { if (++count > 256) throw new InvalidDataException("More than 256 area placement files are present."); yield return new KeyValuePair<string,byte[]>(resource.Name,resource.GetBytes()); } }
            else if (!String.IsNullOrEmpty(Document.SourcePath)) { int count = 0; long total = 0; foreach (string path in Directory.EnumerateFiles(Path.GetDirectoryName(Document.SourcePath),"*.git")) { total += new FileInfo(path).Length; if (++count > 256 || total > 64L*1024*1024) throw new InvalidDataException("Area instance lookup exceeds 256 files or 64 MiB."); yield return new KeyValuePair<string,byte[]>(Path.GetFileName(path),File.ReadAllBytes(path)); } }
        }
        private void OpenSelectedArea()
        {
            CommitPending(); if (lvwInstances.SelectedItems.Count != 1) return; var instance = (DoorInstanceReference)lvwInstances.SelectedItems[0].Tag;
            if (OpenInstanceArea != null) OpenInstanceArea(instance);
            else { if (String.IsNullOrEmpty(Document.SourcePath)) throw new InvalidOperationException("This host did not provide an Area Editor connection. Open the containing module to edit its placements."); string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),Path.GetFileNameWithoutExtension(instance.ResourceName) + ".are"); if (!File.Exists(path)) throw new FileNotFoundException("The associated area definition is missing: " + path); using (var area = new OdysseyAreaEditorForm()) { area.BindSession(session); area.LoadFile(path,Document.IsReadOnly,Game); area.SelectPlacement(Odyssey.Classes.Systems.Editor.Modules.AreaObjectKind.Door,instance.Index); area.ShowDialog(this); } }
            resourceCache.Clear(); RefreshDocument();
        }
        private string SelectedScript() => dgvScripts.CurrentRow?.Tag as string;
        private static string EventName(string field) { switch (field) { case "OnInvDisturbed": return "Inventory changed"; case "OnMeleeAttacked": return "Melee attack"; case "OnSpellCastAt": return "Force power targeted"; case "OnFailToOpen": return "Failed to open"; default: return System.Text.RegularExpressions.Regex.Replace(field.Substring(2),"([a-z])([A-Z])","$1 $2"); } }
        private void AssignScript(bool create)
        {
            RequireWritable(); CommitPending(); string field = SelectedScript(); if (field == null) return; string name = RequestText(create ? "New event script name, without extension" : "Assigned script ResRef, without extension",DialogueGraph.Get(Document.Model,0,field,"")); if (name == null) return; clsDialogTlkEditor.ValidateSoundResRef(name);
            string path = null; if (create) { if (name.Length == 0) throw new ArgumentException("Enter a script name."); if (Resolve(name + ".nss") != null || Resolve(name + ".ncs") != null) throw new IOException("That script already exists in this resource context. Choose another name or use Edit."); var source = ScriptDocument.Load(Encoding.ASCII.GetBytes("void main()\r\n{\r\n    // " + field + "\r\n}\r\n"),name + ".nss",Game,false); var request = SaveDocumentRequest.ForScript(source,null); var write = request.Write; request.Write = (output,format,open,overwrite,backup) => { Guard(output); clsDialogTlkEditor.ValidateSoundResRef(Path.GetFileNameWithoutExtension(output)); string result = write(output,format,open,overwrite,backup); path = output; return result; }; if (!RequestSaveAs(request) || path == null) return; name = Path.GetFileNameWithoutExtension(path); }
            Edit("Assign " + field,m => DoorEditing.Set(m,field,GFFField.GFF_CResRef,name)); if (create) { rtbOutput.AppendText("Saved NSS source: " + path + ". Compile it and include its NCS with the module before deployment.\r\n"); OpenWorkingScript(path); }
        }
        private void EditScript() { CommitPending(); string field = SelectedScript(); if (field == null) return; string name = DialogueGraph.Get(Document.Model,0,field,""); if (name.Length == 0) return; OpenRelated(name + (Resolve(name + ".nss") == null ? ".ncs" : ".nss")); }
    }
}
