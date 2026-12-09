// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Resources.Search;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Services
{
    public interface IDesktopSearchDocument
    {
        // Called on the UI thread; commits validated drafts without saving to disk.
        IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content);
    }
    public sealed class DesktopSearchResource
    {
        public ResourceSearchInput Input { get; set; }
        public Action<bool> Open { get; set; }
        public BrowserResource BrowserResource { get; set; }
        public static void ShowText(Form owner,string name,string text)
        { using (var view = new Form { Text = name + " (read-only search snapshot)",Width = 800,Height = 600,StartPosition = FormStartPosition.CenterParent }) { var editor = new RichTextBox { Dock = DockStyle.Fill,ReadOnly = true,Text = text,WordWrap = false,DetectUrls = false }; view.Controls.Add(editor); view.ShowDialog(owner); } }
        public static DesktopSearchResource Buffer(Form owner,DesktopSession session,string name,int game,Func<byte[]> read,bool content,string extension = null,Func<string,byte[]> resolve = null)
        {
            byte[] bytes = content && ResourceContentSearch.CanSearchContent(extension == null ? name : Path.ChangeExtension(name,extension)) ? read() : null;
            if (bytes != null && bytes.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB search snapshot limit.");
            return new DesktopSearchResource { Input = new ResourceSearchInput { Name = name,ContentExtension = extension,Source = "Open document / " + owner.Text,GameIndex = game,Length = bytes == null ? -1 : bytes.Length,ReadBytes = () => bytes ?? new byte[0] },Open = readOnly => { if (owner.IsDisposed) throw new InvalidOperationException("This document has closed. Run the search again."); if (!readOnly) { if (bytes != null && !bytes.SequenceEqual(read())) throw new InvalidOperationException("This document changed after the search. Run it again before opening this match."); owner.Show(); owner.Activate(); return; } byte[] snapshot = bytes ?? read(); if (ResourceDocuments.KindFor(name) == ResourceDocumentKind.Unsupported && ResourceContentSearch.CanSearchContent(name)) { ShowText(owner,name,Odyssey.Classes.Systems.Editor.Text.ScriptDocument.Load(snapshot,name,game,true).Editor.Text); return; } EmbeddedResourceEditor.Open(owner,session,extension == null ? name : Path.ChangeExtension(name,extension),snapshot,game,true,null,resolve); } };
        }
    }
}
namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyGFFEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyDialogueEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyCreatureEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyItemEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyPlaceableEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyDoorEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyMerchantEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class OdysseyJournalEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Model.GameVersionIndex,Document.GetBytes,content,"." + Document.Model.FileType.Trim().ToLowerInvariant()) }; }
    }
    public partial class Odyssey2DAEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { if (!dgvTable.EndEdit()) throw new InvalidOperationException("Finish or revert the invalid table cell before searching."); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.Editor.KotorVersionIndex,() => Document.Serialize(Odyssey.Classes.Systems.Editor.TwoDA.TwoDaFormat.Text),content,".2da") }; }
    }
    public partial class OdysseyTalkTableEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); return new[] { DesktopSearchResource.Buffer(this,session,Document.ResourceName,Document.GameIndex,Document.GetBytes,content,".tlk") }; }
    }
    public partial class OdysseyScriptEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { return (allTabs ? Documents : active == null ? Enumerable.Empty<ScriptTab>() : new[] { active }).Select(tab => { var resource = DesktopSearchResource.Buffer(this,session,tab.Name,tab.Game,() => tab.Source == null ? (byte[])tab.Compiled.Clone() : tab.Source.GetBytes(),content); var open = resource.Open; resource.Open = readOnly => { if (!readOnly) { if (IsDisposed || !Documents.Contains(tab)) throw new InvalidOperationException("The source tab has closed."); SelectDocument(tab); } open(readOnly); }; return resource; }); }
    }
    public partial class OdysseyModuleEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); var parent = Document; return parent.Archive.Resources.Select(item => { var resource = DesktopSearchResource.Buffer(this,session,item.Name,parent.GameIndex,item.GetBytes,content); resource.Open = readOnly => { if (IsDisposed || Document != parent) throw new InvalidOperationException("The module has changed; run the search again."); var current = parent.Archive.Find(item.Name); if (current == null || content && resource.Input.Length >= 0 && !resource.Input.ReadBytes().SequenceEqual(current.GetBytes())) throw new InvalidOperationException("This resource changed after the search. Run it again."); EditResource(item.Name,readOnly); }; return resource; }); }
    }
    public partial class OdysseyAreaEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitPending(); var parent = Document; return parent.Resources.Resources.Select(item => { var resource = DesktopSearchResource.Buffer(this,session,item.Name,parent.GameIndex,item.GetBytes,content); resource.Open = readOnly => { if (IsDisposed || Document != parent) throw new InvalidOperationException("The area has changed; run the search again."); var current = parent.FindResource(item.Name); if (current == null || content && resource.Input.Length >= 0 && !resource.Input.ReadBytes().SequenceEqual(current.GetBytes())) throw new InvalidOperationException("This resource changed after the search. Run it again."); OpenResourceEditor(item.Name,current.GetBytes(),parent.GameIndex,readOnly || parent.Resources.IsReadOnly,bytes => parent.PutResource(Odyssey.Classes.Systems.Editor.Archives.ArchiveResource.FromFileName(item.Name,bytes),true)); }; return resource; }); }
    }
    public partial class OdysseyWalkmeshEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { return new[] { DesktopSearchResource.Buffer(this,session,Document.Name,Document.GameIndex,Document.GetBytes,content) }; }
    }
    public partial class OdysseyModelEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { CommitClassification(); return new[] { DesktopSearchResource.Buffer(this,session,resourceName,gameIndex,() => Document == null ? (byte[])binaryMdl.Clone() : Document.GetBytes(),content,Document == null ? null : ".ascii",name => name.Equals(Path.ChangeExtension(resourceName,".mdx"),StringComparison.OrdinalIgnoreCase) && binaryMdx != null ? binaryMdx : ResourceResolver?.Invoke(name)) }; }
    }
    public partial class OdysseyTextureEditorForm : IDesktopSearchDocument
    {
        public IEnumerable<DesktopSearchResource> CaptureSearchResources(bool allTabs,bool content)
        { if (Document == null) return Enumerable.Empty<DesktopSearchResource>(); CommitTxi(); return new[] { DesktopSearchResource.Buffer(this,session,Document.Name,Document.GameIndex,() => Document.Serialize(Document.Format),content),DesktopSearchResource.Buffer(this,session,Path.ChangeExtension(Document.Name,".txi"),Document.GameIndex,Document.GetTxiBytes,content) }; }
    }
}
