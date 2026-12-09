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
using Odyssey.Classes.Systems.Editor.Doors;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using Odyssey.Classes.Systems.ModelSystem.Preview;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyDoorEditorForm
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
        private void ClearPreview() { previewModel = null; previewTextures.Clear(); thumbnail?.Dispose(); thumbnail = null; previewStatus = "Refresh Preview to inspect the current appearance."; pnlPreview.Invalidate(); }
        private void LoadReferences()
        {
            references?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); ClearPreview();
            if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new CreatureReferences(Game,Resolve,talkTable); bool previous = rendering; rendering = true; try { FillChoice(cboGenericType,"genericdoors","label",false); FillChoice(cboFaction,"repute","label",false); FillChoice(cboTrapType,"traps","name",true); } finally { rendering = previous; }
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null; byte[] result; if (resourceCache.TryGetValue(name,out result)) return result;
            result = ResourceResolver?.Invoke(name); if (result == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource preview limit."); result = File.ReadAllBytes(path); } }
            if (result == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) result = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.'));
            if (result != null && result.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB resource preview limit."); if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (result == null ? 0L : result.Length) <= 128L*1024*1024) resourceCache[name] = result; return result;
        }
        private void RefreshOverview()
        { stlScripts.Text = "Assigned scripts: " + DoorEditing.ScriptFields.Count(f => !String.IsNullOrEmpty(DialogueGraph.Get(Document.Model,0,f,""))); if (Document.HasChanges) ClearPreview(); }
        private void InitializePreview()
        {
            lblPreview.Visible = false; pnlPreview.BackColor = Color.FromArgb(25,29,37); typeof(Control).GetProperty("DoubleBuffered",System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlPreview,true,null);
            pnlPreview.Paint += delegate(object sender,PaintEventArgs e) { if (thumbnail != null) e.Graphics.DrawImage(thumbnail,new Rectangle(0,0,pnlPreview.Width,Math.Max(16,pnlPreview.Height-34))); using (var brush = new SolidBrush(Color.Gainsboro)) e.Graphics.DrawString(previewStatus,Font,brush,new RectangleF(6,thumbnail == null ? 10 : pnlPreview.Height-32,pnlPreview.Width-12,thumbnail == null ? pnlPreview.Height-15 : 32)); };
            OdysseyDesktop.Services.ResizeCoordinator.AttachPreview(pnlPreview, RefreshThumbnail);
            pnlPreview.MouseDown += delegate(object sender,MouseEventArgs e) { if (e.Button == MouseButtons.Left) { previewDrag = e.Location; pnlPreview.Capture = true; } };
            pnlPreview.MouseMove += delegate(object sender,MouseEventArgs e) { if (previewDrag.HasValue) { previewSettings.Yaw += (e.X-previewDrag.Value.X)*.02; previewSettings.Pitch = Math.Max(-1.5,Math.Min(1.5,previewSettings.Pitch+(e.Y-previewDrag.Value.Y)*.02)); previewDrag = e.Location; RefreshThumbnail(); } }; pnlPreview.MouseUp += delegate { previewDrag = null; pnlPreview.Capture = false; };
            Wire(() => { previewSettings.Yaw = .5; previewSettings.Pitch = .3; RefreshThumbnail(); },tsbResetCamera); btnOpenModel.Click += delegate { Run(OpenModelPreview); };
            var menu = new ContextMenuStrip(components); foreach (string option in new[] { "Textures","Wireframe","Grid","Axes","Bounds" }) { var property = typeof(ModelThumbnailSettings).GetProperty(option); var item = new ToolStripMenuItem(option) { CheckOnClick = true,Checked = (bool)property.GetValue(previewSettings,null) }; item.CheckedChanged += delegate { property.SetValue(previewSettings,item.Checked,null); RefreshThumbnail(); }; menu.Items.Add(item); } pnlPreview.ContextMenuStrip = menu;
            btnOpenWalkmesh.Click += delegate { Run(() => { CommitPending(); var names = Walkmeshes(); if (names.Length == 0) throw new FileNotFoundException("No door walkmesh was found for this model."); OpenRelated(names[0]); }); };
            var walkmeshMenu = new ContextMenuStrip(components); walkmeshMenu.Opening += delegate { walkmeshMenu.Items.Clear(); foreach (string name in Walkmeshes()) { string selected = name; walkmeshMenu.Items.Add(name,null,delegate { Run(() => OpenRelated(selected)); }); } }; txtWalkmesh.ContextMenuStrip = walkmeshMenu;
            ttpEditor.SetToolTip(pnlPreview,"Static SDK preview. Drag to orbit. Textures use diffuse sampling with alpha cutoff; animation, lights, transparency blending and shaders require the full model/game context.");
            OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve);
            lvwDependencies.DoubleClick += delegate { if (lvwDependencies.SelectedItems.Count == 1) Run(() => OpenRelated(lvwDependencies.SelectedItems[0].Text)); };
        }
        private void OpenRelated(string name) { CommitPending(); byte[] bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Referenced resource not found in this door's module, local folder or selected game: " + name); if (session == null) throw new InvalidOperationException("Bind an SDK desktop session to open related editors."); OpenReferenceEditor(name,bytes,Game); }
        private string ModelName => references.Cell("genericdoors",DefinitionId("GenericType"),"modelname");
        private void OpenModelPreview() { CommitPending(); if (ModelName.Length == 0) throw new InvalidOperationException("The door appearance could not be resolved. Configure the selected game or provide genericdoors.2da."); OpenRelated(ModelName + ".mdl"); }
        private TextureLevel PreviewTexture(string name)
        { TextureLevel level; if (previewTextures.TryGetValue(name,out level)) return level; string filename = name + ".tpc"; byte[] bytes = Resolve(filename); if (bytes == null) { filename = name + ".tga"; bytes = Resolve(filename); } level = bytes == null ? null : TextureCodec.Decode(bytes,filename).Faces[0][0]; if (previewTextures.Count >= 128 || previewTextures.Values.Sum(v => v == null ? 0L : v.Pixels.Length) + (level == null ? 0L : level.Pixels.Length) > 64L*1024*1024) throw new InvalidDataException("Door preview texture cache exceeds its limit."); previewTextures.Add(name,level); return level; }
        private void RefreshPreview()
        {
            ClearPreview(); try { string name = ModelName; if (name.Length == 0) throw new InvalidOperationException("Resolve the appearance through genericdoors.2da first."); byte[] bytes = Resolve(name + ".mdl"); if (bytes == null) throw new FileNotFoundException(name + ".mdl was not found."); bool binary = bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0; if (binary && Game < 0) throw new InvalidOperationException("Choose K1 or K2 before reading binary models."); previewModel = binary ? BinaryModel.ReadForInspection(bytes,Resolve(name + ".mdx"),Game == 1) : AsciiModel.Parse(Encoding.UTF8.GetString(bytes),false); previewStatus = "Static model · " + previewModel.Nodes.Where(n => n.Mesh != null && n.Mesh.Render).Sum(n => n.Mesh.FaceCount) + " triangles"; RefreshThumbnail(); } catch (Exception error) { previewStatus = error.Message; Report(error); } pnlPreview.Invalidate();
        }
        private void RefreshThumbnail()
        {
            thumbnail?.Dispose(); thumbnail = null; if (previewModel != null) try { thumbnail = ModelThumbnailRenderer.Render(previewModel,Math.Max(16,Math.Min(1024,pnlPreview.Width)),Math.Max(16,Math.Min(1024,pnlPreview.Height-34)),previewSettings,PreviewTexture); } catch (Exception error) { previewStatus = error.Message; Report(error); } pnlPreview.Invalidate();
        }
        private string[] Walkmeshes() { string name = ModelName; if (name.Length == 0) return new string[0]; return Enumerable.Range(0,3).Select(i => name + i + ".dwk").Where(file => Resolve(file) != null).ToArray(); }
        private void ValidateResource()
        {
            CommitPending(); LoadReferences(); RefreshDocument(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); var warnings = new List<string>(DoorEditing.Validate(Document.Model));
            foreach (var pair in new[] { Tuple.Create("GenericType","genericdoors"),Tuple.Create("Faction","repute") }.Concat(CreatureEditing.Number(Document.Model,0,"TrapFlag") == 0 ? new Tuple<string,string>[0] : new[] { Tuple.Create("TrapType","traps") })) if (!references.Choices(pair.Item2,"label",false).Any(c => c.ID == DefinitionId(pair.Item1))) warnings.Add(pair.Item1 + " row " + DialogueGraph.Get(Document.Model,0,pair.Item1,"0") + " could not be resolved in " + pair.Item2 + ".2da. Supply the matching definition table or correct the ID.");
            warnings.AddRange(references.Problems); foreach (string warning in warnings) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","UTD","Door",warning }));
            var names = new List<string> { "genericdoors.2da","repute.2da" }; foreach (string field in DoorEditing.ScriptFields) { string name = DialogueGraph.Get(Document.Model,0,field,""); if (name.Length > 0) names.Add(name + ".ncs"); } string conversation = DialogueGraph.Get(Document.Model,0,"Conversation",""); if (conversation.Length > 0) names.Add(conversation + ".dlg");
            if (ModelName.Length > 0) { names.Add(ModelName + ".mdl"); names.AddRange(Enumerable.Range(0,3).Select(i => ModelName + i + ".dwk")); byte[] bytes = Resolve(ModelName + ".mdl"); if (bytes != null && bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0) names.Add(ModelName + ".mdx"); }
            if (CreatureEditing.Number(Document.Model,0,"TrapFlag") != 0) { names.Add("traps.2da"); string script = references.Cell("traps",DefinitionId("TrapType"),"trapscript"); if (script.Length > 0) names.Add(script + ".ncs"); }
            foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase)) { bool found = false; string status; try { found = Resolve(name) != null; status = found ? "Found" : "Missing from current resource context"; } catch (Exception error) { status = error.Message; } lvwDependencies.Items.Add(new ListViewItem(new[] { name,Path.GetExtension(name),"Module / local folder / selected game",status })); if (!found) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","DEPENDENCY",name,status + ". Check whether this resource/state is used before deployment." })); }
            lvwValidation.Items.Add(new ListViewItem(new[] { "Info","SCOPE","Runtime","Stored values and explicit references checked. Script-controlled locks, traps, transitions and combat need game testing." })); stlErrors.Text = "Review: " + (lvwValidation.Items.Count-1); stlStatus.Text = "Validation complete; review the reported fields and resources.";
        }
    }
}
