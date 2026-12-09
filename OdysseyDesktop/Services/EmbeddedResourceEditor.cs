// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;
using OdysseyDesktop.Forms.EditorMenu;

namespace OdysseyDesktop.Services
{
    /// <summary>Opens a resource copy; Save commits to its owning module only after serialization succeeds.</summary>
    internal static class EmbeddedResourceEditor
    {
        internal static void Open(Form owner, DesktopSession session, string name, byte[] bytes, int game, bool readOnly, Action<byte[]> save, Func<string, byte[]> resolve = null, Action<System.Collections.Generic.IDictionary<string, byte[]>> savePackage = null)
        {
            Form form;
            switch (ResourceDocuments.KindFor(name))
            {
                case ResourceDocumentKind.Door:
                    var door = new OdysseyDoorEditorForm(); door.BindSession(session); door.ResourceResolver = resolve;
                    var moduleOwner = owner as OdysseyModuleEditorForm; var areaOwner = owner as OdysseyAreaEditorForm;
                    if (moduleOwner != null) { var parent = moduleOwner.Document; door.ContextResources = () => parent.Archive.Resources; door.OpenInstanceArea = instance => { if (moduleOwner.Document != parent) throw new InvalidOperationException("The parent module changed; reopen the door."); using (var area = moduleOwner.CreateAreaEditor(Path.GetFileNameWithoutExtension(instance.ResourceName),readOnly)) { area.SelectPlacement(Odyssey.Classes.Systems.Editor.Modules.AreaObjectKind.Door,instance.Index); area.ShowDialog(door); } }; }
                    else if (areaOwner != null) { var parent = areaOwner.Document; door.ContextResources = () => parent.Resources.Resources; door.OpenInstanceArea = instance => { if (areaOwner.Document != parent) throw new InvalidOperationException("The parent area changed; reopen the door."); using (var area = areaOwner.CreateRelatedAreaEditor(Path.GetFileNameWithoutExtension(instance.ResourceName),readOnly)) { area.SelectPlacement(Odyssey.Classes.Systems.Editor.Modules.AreaObjectKind.Door,instance.Index); area.ShowDialog(door); } }; }
                    door.LoadResource(bytes,name,game,readOnly); form = door; break;
                case ResourceDocumentKind.Journal:
                    var journal = new OdysseyJournalEditorForm(); journal.BindSession(session); journal.ResourceResolver = resolve;
                    var journalModule = owner as OdysseyModuleEditorForm; var journalArea = owner as OdysseyAreaEditorForm;
                    if (journalModule != null) { var parent = journalModule.Document; journal.ContextResources = () => parent.Archive.Resources; }
                    else if (journalArea != null) { var parent = journalArea.Document; journal.ContextResources = () => parent.Resources.Resources; }
                    journal.LoadResource(bytes,name,game,readOnly); form = journal; break;
                case ResourceDocumentKind.Merchant: var merchant = new OdysseyMerchantEditorForm(); merchant.BindSession(session); merchant.ResourceResolver = resolve; merchant.LoadResource(bytes,name,game,readOnly); form = merchant; break;
                case ResourceDocumentKind.Placeable: var placeable = new OdysseyPlaceableEditorForm(); placeable.BindSession(session); placeable.ResourceResolver = resolve; placeable.LoadResource(bytes,name,game,readOnly); form = placeable; break;
                case ResourceDocumentKind.Item: var item = new OdysseyItemEditorForm(); item.BindSession(session); item.ResourceResolver = resolve; item.LoadResource(bytes,name,game,readOnly); form = item; break;
                case ResourceDocumentKind.Creature: var creature = new OdysseyCreatureEditorForm(); creature.BindSession(session); creature.ResourceResolver = resolve; creature.LoadResource(bytes,name,game,readOnly); form = creature; break;
                case ResourceDocumentKind.Area: // A single-resource host can edit ARE fields only; module hosts open the complete area package.
                case ResourceDocumentKind.Gff: var gff = new OdysseyGFFEditorForm(); gff.BindSession(session); gff.LoadResource(bytes, name, game, readOnly); form = gff; break;
                case ResourceDocumentKind.Dialogue: var dialogue = new OdysseyDialogueEditorForm(); dialogue.BindSession(session); dialogue.LoadResource(bytes, name, game, readOnly); form = dialogue; break;
                case ResourceDocumentKind.Table: var table = new Odyssey2DAEditorForm(); table.BindSession(session); table.LoadResource(bytes, name, game, readOnly); form = table; break;
                case ResourceDocumentKind.TalkTable: var tlk = new OdysseyTalkTableEditorForm(); tlk.BindSession(session); tlk.LoadResource(bytes, name, game, readOnly); form = tlk; break;
                case ResourceDocumentKind.Script: var script = new OdysseyScriptEditorForm(); script.BindSession(session); script.LoadBytes(bytes, name, owner.Text, readOnly, game); form = script; break;
                case ResourceDocumentKind.Walkmesh: var walkmesh = new OdysseyWalkmeshEditorForm(); walkmesh.BindSession(session); walkmesh.LoadResource(bytes, name, game, readOnly); form = walkmesh; break;
                case ResourceDocumentKind.Model: var model = new OdysseyModelEditorForm(); model.BindSession(session); model.ResourceResolver = resolve; model.LoadResource(bytes, name, game, readOnly); form = model; break;
                case ResourceDocumentKind.Texture: var texture = new OdysseyTextureEditorForm(); texture.BindSession(session); texture.LoadResource(bytes, name, game, readOnly, resolve == null || Path.GetExtension(name).Equals(".tpc", StringComparison.OrdinalIgnoreCase) ? null : resolve(Path.ChangeExtension(name, ".txi"))); form = texture; break;
                default: Preview(owner, name, bytes); return;
            }
            using (form)
            {
                ((IContainerDocument)form).SaveToContainer = request => { if (readOnly || save == null) throw new InvalidOperationException("The containing module is read-only."); if (!String.Equals(request.Name, name, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("This document is not the resource opened from the module. Use Save As, then import it into the module."); if (ResourceDocuments.KindFor(name) == ResourceDocumentKind.Texture && Odyssey.Classes.Systems.Editor.Textures.TextureCodec.FormatFor(name) != request.CurrentFormat) throw new InvalidOperationException("The converted texture uses a new extension. Save As, then import it into the module."); byte[] output = request.Serialize(request.CurrentFormat); var siblings = request.AdditionalFiles == null ? new System.Collections.Generic.Dictionary<string, byte[]>() : request.AdditionalFiles(name, request.CurrentFormat); if (siblings.Count == 0) save(output); else { if (savePackage == null) throw new InvalidOperationException("This host cannot save a texture/TXI pair together. Use Save As for the complete package."); siblings.Add(name, output); savePackage(siblings); } request.AcceptContainerSave(); return true; };
                form.Text += " — module resource (Save updates the module buffer)"; form.StartPosition = FormStartPosition.CenterParent; form.ShowDialog(owner);
            }
        }
        private static void Preview(Form owner, string name, byte[] bytes)
        {
            var report = ResourceHeaderInspector.Inspect(name, bytes); var text = new StringBuilder(name + "\r\n" + bytes.Length + " bytes\r\n\r\n");
            foreach (string line in report.Checks) text.AppendLine(line); foreach (string line in report.Errors) text.AppendLine("Error: " + line); foreach (string line in report.Warnings) text.AppendLine("Warning: " + line); foreach (string line in report.SkippedChecks) text.AppendLine("Not checked: " + line);
            text.AppendLine("\r\nRead-only preview. Use Extract for this resource until its dedicated editor is connected.\r\n");
            for (int offset = 0; offset < Math.Min(bytes.Length, 4096); offset += 16) text.AppendLine(offset.ToString("X8") + "  " + BitConverter.ToString(bytes, offset, Math.Min(16, bytes.Length - offset)));
            using (var preview = new Form { Text = name + " — read-only inspection", Size = new Size(820, 600), StartPosition = FormStartPosition.CenterParent }) { preview.Controls.Add(new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, Text = text.ToString(), Font = new Font(FontFamily.GenericMonospace, 9) }); preview.ShowDialog(owner); }
        }
    }
}
