// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Placeables;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Preview;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyPlaceableEditorForm
    {
        private CreatureReferences references;
        private clsDialogTlk talkTable;
        private readonly Dictionary<string,byte[]> resourceCache = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string,TextureLevel> previewTextures = new Dictionary<string,TextureLevel>(StringComparer.OrdinalIgnoreCase);
        private readonly ModelThumbnailSettings previewSettings = new ModelThumbnailSettings();
        private ModelDocument previewModel;
        private Bitmap thumbnail;
        private string previewStatus = "Refresh Preview to inspect the model.";
        private Point? previewDrag;
        public Action<string,byte[],int> OpenReferenceEditor { get; set; }
        private void ClearPreview() { previewModel = null; previewTextures.Clear(); thumbnail?.Dispose(); thumbnail = null; previewStatus = "Refresh Preview to inspect the current appearance."; pnlModelPreview.Invalidate(); }
        private void LoadReferences()
        {
            references?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); ClearPreview();
            if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new CreatureReferences(Game,Resolve,talkTable); bool previous = rendering; rendering = true; try { FillChoice(cboAppearance,"placeables","strref",true); FillChoice(cboFaction,"repute","label",false); FillChoice(cboTrapType,"traps","name",true); } finally { rendering = previous; }
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null; byte[] result; if (resourceCache.TryGetValue(name,out result)) return result;
            result = ResourceResolver?.Invoke(name); if (result == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource preview limit."); result = File.ReadAllBytes(path); } }
            if (result == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) result = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.'));
            if (result != null && result.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource preview limit."); if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (result == null ? 0L : result.Length) <= 128L*1024*1024) resourceCache[name] = result; return result;
        }
        private void RefreshOverview()
        {
            lblOverviewName.Text = references.Localized(Localized("LocName")); lblOverviewTag.Text = "Tag: " + DialogueGraph.Get(Document.Model,0,"Tag",""); lblOverviewAppearance.Text = "Appearance: " + references.Name("placeables",DefinitionId("Appearance"),"strref",true); lblOverviewInventory.Text = "Inventory records: " + PlaceableEditing.Inventory(Document.Model).Length;
            lblOverviewScripts.Text = "Scripts assigned: " + PlaceableEditing.ScriptFields.Count(s => !String.IsNullOrEmpty(DialogueGraph.Get(Document.Model,0,s,""))); stlInventory.Text = lblOverviewInventory.Text; stlScripts.Text = lblOverviewScripts.Text; if (Document.HasChanges) ClearPreview();
        }
        private void InitializePreview()
        {
            lblModelPreview.Visible = false; pnlModelPreview.BackColor = Color.FromArgb(25,29,37); typeof(Control).GetProperty("DoubleBuffered",System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlModelPreview,true,null);
            pnlModelPreview.Paint += delegate(object sender,PaintEventArgs e) { if (thumbnail != null) e.Graphics.DrawImage(thumbnail,new Rectangle(0,0,pnlModelPreview.Width,Math.Max(16,pnlModelPreview.Height-34))); using (var brush = new SolidBrush(Color.Gainsboro)) e.Graphics.DrawString(previewStatus,Font,brush,new RectangleF(6,thumbnail == null ? 10 : pnlModelPreview.Height-32,pnlModelPreview.Width-12,thumbnail == null ? pnlModelPreview.Height-15 : 32)); };
            OdysseyDesktop.Services.ResizeCoordinator.AttachPreview(pnlModelPreview, RefreshThumbnail);
            pnlModelPreview.MouseDown += delegate(object sender,MouseEventArgs e) { if (e.Button == MouseButtons.Left) { previewDrag = e.Location; pnlModelPreview.Capture = true; } };
            pnlModelPreview.MouseMove += delegate(object sender,MouseEventArgs e) { if (previewDrag.HasValue) { previewSettings.Yaw += (e.X-previewDrag.Value.X)*.02; previewSettings.Pitch = Math.Max(-1.5,Math.Min(1.5,previewSettings.Pitch+(e.Y-previewDrag.Value.Y)*.02)); previewDrag = e.Location; RefreshThumbnail(); } }; pnlModelPreview.MouseUp += delegate { previewDrag = null; pnlModelPreview.Capture = false; };
            foreach (var control in new[] { chkPreviewGrid,chkPreviewAxes,chkPreviewWireframe,chkPreviewTextures,chkPreviewBounds }) control.CheckedChanged += delegate { RefreshThumbnail(); };
            btnResetCamera.Click += delegate { previewSettings.Yaw = .5; previewSettings.Pitch = .3; RefreshThumbnail(); }; btnResolveAppearance.Click += delegate { Run(() => { CommitPending(); RefreshPreview(); }); }; btnOpenModel.Click += delegate { Run(OpenModelPreview); };
            ttpEditor.SetToolTip(pnlModelPreview,"Static SDK preview. Drag to orbit. Textures use diffuse sampling with alpha cutoff; animation, lights, transparency blending and shaders require the full model/game context.");
            OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve);
            Wire(() => { if (lvwDependencies.SelectedItems.Count == 1) OpenRelated(lvwDependencies.SelectedItems[0].Text); },mnuDependencyOpen); Wire(() => { if (lvwDependencies.SelectedItems.Count == 1) Clipboard.SetText(lvwDependencies.SelectedItems[0].Text); },mnuDependencyCopy); Wire(ValidateResource,mnuDependencyRefresh); lvwDependencies.DoubleClick += delegate { if (lvwDependencies.SelectedItems.Count == 1) Run(() => OpenRelated(lvwDependencies.SelectedItems[0].Text)); };
        }
        private void OpenRelated(string name) { CommitPending(); byte[] bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Referenced resource not found in this placeable's module, local folder or selected game: " + name); if (session == null) throw new InvalidOperationException("Bind an SDK desktop session to open related editors."); OpenReferenceEditor(name,bytes,Game); }
        private string ModelName => references.Cell("placeables",DefinitionId("Appearance"),"modelname");
        private void OpenModelPreview() { CommitPending(); if (ModelName.Length == 0) throw new InvalidOperationException("The placeable appearance could not be resolved. Configure the selected game or provide placeables.2da."); OpenRelated(ModelName + ".mdl"); }
        private TextureLevel PreviewTexture(string name)
        { TextureLevel level; if (previewTextures.TryGetValue(name,out level)) return level; string filename = name + ".tpc"; byte[] bytes = Resolve(filename); if (bytes == null) { filename = name + ".tga"; bytes = Resolve(filename); } level = bytes == null ? null : TextureCodec.Decode(bytes,filename).Faces[0][0]; if (previewTextures.Count >= 128 || previewTextures.Values.Sum(v => v == null ? 0L : v.Pixels.Length) + (level == null ? 0L : level.Pixels.Length) > 64L*1024*1024) throw new InvalidDataException("Placeable preview texture cache exceeds its limit."); previewTextures.Add(name,level); return level; }
        private void RefreshPreview()
        {
            ClearPreview(); try { string name = ModelName; if (name.Length == 0) throw new InvalidOperationException("Resolve the appearance through placeables.2da first."); byte[] bytes = Resolve(name + ".mdl"); if (bytes == null) throw new FileNotFoundException(name + ".mdl was not found."); bool binary = bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0; if (binary && Game < 0) throw new InvalidOperationException("Choose K1 or K2 before reading binary models."); previewModel = binary ? BinaryModel.ReadForInspection(bytes,Resolve(name + ".mdx"),Game == 1) : AsciiModel.Parse(Encoding.UTF8.GetString(bytes),false); previewStatus = "Static model · " + previewModel.Nodes.Where(n => n.Mesh != null && n.Mesh.Render).Sum(n => n.Mesh.FaceCount) + " triangles"; RefreshThumbnail(); } catch (Exception error) { previewStatus = error.Message; Report(error); } pnlModelPreview.Invalidate();
        }
        private void RefreshThumbnail()
        {
            thumbnail?.Dispose(); thumbnail = null; if (previewModel != null) try { previewSettings.Grid = chkPreviewGrid.Checked; previewSettings.Axes = chkPreviewAxes.Checked; previewSettings.Wireframe = chkPreviewWireframe.Checked; previewSettings.Textures = chkPreviewTextures.Checked; previewSettings.Bounds = chkPreviewBounds.Checked; thumbnail = ModelThumbnailRenderer.Render(previewModel,Math.Max(16,Math.Min(1024,pnlModelPreview.Width)),Math.Max(16,Math.Min(1024,pnlModelPreview.Height-34)),previewSettings,PreviewTexture); } catch (Exception error) { previewStatus = error.Message; Report(error); } pnlModelPreview.Invalidate();
        }
        private void ValidateResource()
        {
            CommitPending(); LoadReferences(); RefreshDocument(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); var warnings = new List<string>(PlaceableEditing.Validate(Document.Model));
            foreach (var pair in new[] { Tuple.Create("Appearance","placeables"),Tuple.Create("Faction","repute") }.Concat(CreatureEditing.Number(Document.Model,0,"TrapFlag") == 0 ? new Tuple<string,string>[0] : new[] { Tuple.Create("TrapType","traps") })) if (!references.Choices(pair.Item2,"label",false).Any(c => c.ID == DefinitionId(pair.Item1))) warnings.Add(pair.Item1 + " row " + DialogueGraph.Get(Document.Model,0,pair.Item1,"0") + " could not be resolved in " + pair.Item2 + ".2da. Supply the matching definition table or correct the ID.");
            warnings.AddRange(references.Problems); foreach (string warning in warnings) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","UTP","Placeable",warning }));
            var names = new List<string> { "placeables.2da","repute.2da" }; foreach (string field in PlaceableEditing.ScriptFields) { string name = DialogueGraph.Get(Document.Model,0,field,""); if (name.Length > 0) names.Add(name + ".ncs"); } string conversation = DialogueGraph.Get(Document.Model,0,"Conversation",""); if (conversation.Length > 0) names.Add(conversation + ".dlg"); foreach (int s in PlaceableEditing.Inventory(Document.Model)) names.Add(DialogueGraph.Get(Document.Model,s,"InventoryRes","") + ".uti");
            if (ModelName.Length > 0) { names.Add(ModelName + ".mdl"); byte[] bytes = Resolve(ModelName + ".mdl"); if (bytes != null && bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0) names.Add(ModelName + ".mdx"); }
            if (CreatureEditing.Number(Document.Model,0,"TrapFlag") != 0) { names.Add("traps.2da"); string script = references.Cell("traps",DefinitionId("TrapType"),"trapscript"); if (script.Length > 0) names.Add(script + ".ncs"); }
            foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase)) { bool found = false; string status; try { found = Resolve(name) != null; status = found ? "Found" : "Missing from current resource context"; } catch (Exception error) { status = error.Message; } lvwDependencies.Items.Add(new ListViewItem(new[] { name,Path.GetExtension(name),"Module / local folder / selected game",status })); if (!found) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","DEPENDENCY",name,status + ". Supply it or correct the reference." })); }
            lvwValidation.Items.Add(new ListViewItem(new[] { "Info","SCOPE","Runtime","Stored values and explicit references checked. Locks, traps, scripts, inventory generation and combat require game testing." })); stlErrors.Text = "Review: " + (lvwValidation.Items.Count-1); tabDiagnostics.SelectedTab = tpgValidation; stlStatus.Text = "Validation complete; inspect the reported fields and resources.";
        }
    }
}
