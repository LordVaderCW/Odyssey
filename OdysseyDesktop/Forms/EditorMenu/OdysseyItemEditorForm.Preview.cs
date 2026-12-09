// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Odyssey.Classes.Global.Shared.MathFunctions;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Items;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyItemEditorForm
    {
        private ItemReferences references;
        private clsDialogTlk talkTable;
        private ItemAppearance appearance;
        private readonly Dictionary<string,byte[]> resourceCache = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly List<ModelVector3[]> previewTriangles = new List<ModelVector3[]>();
        private readonly List<string> modelTextures = new List<string>();
        private string previewStatus = "Refresh Preview to resolve the item's model and icon.";
        private double previewYaw = .4;
        private Point? previewDrag;
        public Action<string,byte[],int> OpenReferenceEditor { get; set; }
        private void LoadReferences()
        {
            references?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); appearance = null; previewTriangles.Clear(); modelTextures.Clear();
            picItemIcon.Image?.Dispose(); picItemIcon.Image = null; picAppearanceIcon.Image?.Dispose(); picAppearanceIcon.Image = null;
            if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new ItemReferences(Game,Resolve,talkTable); bool previous = rendering; rendering = true; try { FillChoice(cboBaseItem,"baseitems"); } finally { rendering = previous; }
            txtModelResource.Text = txtTextureResource.Text = txtIconResource.Text = ""; previewStatus = "Refresh Preview to inspect the current item's model and icon."; pnlModelPreview.Invalidate();
        }
        private void RefreshOverview()
        {
            lblItemName.Text = references.Localized(Localized("LocalizedName")); lblItemTag.Text = "Tag: " + DialogueGraph.Get(Document.Model,0,"Tag",""); lblItemBaseType.Text = "Base: " + BaseItem + " — " + references.Name("baseitems",BaseItem);
            lblItemCategory.Text = "Class: " + references.Cell("baseitems",BaseItem,"itemclass"); lblItemCost.Text = "Stored cost: " + DialogueGraph.Get(Document.Model,0,"Cost","0") + " + " + DialogueGraph.Get(Document.Model,0,"AddCost","0"); lblItemPropertyCount.Text = "Properties: " + ItemEditing.Properties(Document.Model).Length;
            stlBaseItem.Text = "Base item: " + BaseItem; stlProperties.Text = lblItemPropertyCount.Text; stlCost.Text = lblItemCost.Text;
            if (Document.HasChanges) { picItemIcon.Image?.Dispose(); picItemIcon.Image = null; picAppearanceIcon.Image?.Dispose(); picAppearanceIcon.Image = null; previewTriangles.Clear(); modelTextures.Clear(); appearance = null; txtModelResource.Text = txtTextureResource.Text = txtIconResource.Text = ""; previewStatus = "Item changed. Refresh Preview to resolve its current appearance."; pnlModelPreview.Invalidate(); }
        }
        private void InitializePreview()
        {
            lblPreviewPlaceholder.Visible = false; pnlModelPreview.BackColor = Color.FromArgb(25,29,37); typeof(Control).GetProperty("DoubleBuffered",System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlModelPreview,true,null);
            pnlModelPreview.Paint += PaintPreview; pnlModelPreview.Resize += delegate { pnlModelPreview.Invalidate(); };
            pnlModelPreview.MouseDown += delegate(object sender,MouseEventArgs e) { if (e.Button == MouseButtons.Left) { previewDrag = e.Location; pnlModelPreview.Capture = true; } };
            pnlModelPreview.MouseMove += delegate(object sender,MouseEventArgs e) { if (previewDrag.HasValue) { previewYaw += (e.X-previewDrag.Value.X)*.02; previewDrag = e.Location; pnlModelPreview.Invalidate(); } };
            pnlModelPreview.MouseUp += delegate { previewDrag = null; pnlModelPreview.Capture = false; };
            ttpEditor.SetToolTip(pnlModelPreview,"Actual static model geometry. Drag to rotate; Preview opens the Model Editor. Equipped armor/body appearance requires a creature context.");
            picItemIcon.SizeMode = picAppearanceIcon.SizeMode = PictureBoxSizeMode.Zoom;
            btnOpenModel.Click += delegate { Run(OpenModelPreview); }; btnOpenTexture.Click += delegate { Run(() => { CommitPending(); RefreshPreview(); if (modelTextures.Count == 0) throw new InvalidOperationException("No model texture was resolved. Inspect the model's materials or a creature wearing this item."); OpenRelated(modelTextures[0]); }); };
            btnOpenIcon.Click += delegate { Run(() => { CommitPending(); appearance = references.Appearance(Document.Model); if (appearance.Icon.Length == 0) throw new FileNotFoundException("The item's icon was not found in this resource context."); OpenRelated(appearance.Icon); }); };
            btnResolveAppearance.Click += delegate { Run(() => { CommitPending(); RefreshPreview(); }); };
            OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve);
            Wire(() => { if (lvwDependencies.SelectedItems.Count == 1) OpenRelated(lvwDependencies.SelectedItems[0].Text); },mnuDependencyOpen);
            Wire(() => { if (lvwDependencies.SelectedItems.Count == 1) Clipboard.SetText(lvwDependencies.SelectedItems[0].Text); },mnuDependencyCopy); Wire(ValidateResource,mnuDependencyRefresh);
            lvwDependencies.DoubleClick += delegate { if (lvwDependencies.SelectedItems.Count == 1) Run(() => OpenRelated(lvwDependencies.SelectedItems[0].Text)); };
        }
        private void OpenRelated(string name) { CommitPending(); byte[] bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Referenced resource not found in the item folder, containing module or selected game: " + name); if (session == null) throw new InvalidOperationException("Bind an SDK desktop session to open related editors."); OpenReferenceEditor(name,bytes,Game); }
        private void OpenModelPreview() { CommitPending(); appearance = references.Appearance(Document.Model); if (appearance.Model.Length == 0) throw new InvalidOperationException(String.Join(" ",appearance.Warnings)); OpenRelated(appearance.Model + ".mdl"); }
        private void RefreshPreview()
        {
            previewTriangles.Clear(); modelTextures.Clear(); picItemIcon.Image?.Dispose(); picItemIcon.Image = null; picAppearanceIcon.Image?.Dispose(); picAppearanceIcon.Image = null; appearance = references.Appearance(Document.Model);
            txtModelResource.Text = appearance.Model; txtIconResource.Text = appearance.Icon; txtTextureResource.Text = "";
            try { if (appearance.Icon.Length > 0) { picItemIcon.Image = TextureCodec.Decode(Resolve(appearance.Icon),appearance.Icon).Faces[0][0].CreateBitmap(); picAppearanceIcon.Image = new Bitmap(picItemIcon.Image); } } catch (Exception error) { Report(error); }
            try {
                if (Game < 0) throw new InvalidOperationException("Choose K1 or K2 before interpreting binary models."); if (appearance.Model.Length == 0) throw new InvalidOperationException(String.Join(" ",appearance.Warnings));
                var model = ReadPreviewModel(appearance.Model); AppendPreview(model,ModelMatrix4x4.Identity);
                foreach (string name in model.Nodes.Where(n => n.Mesh != null).Select(n => n.Mesh.Bitmap).Where(n => !String.IsNullOrEmpty(n) && !n.Equals("NULL",StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase)) { string file = Resolve(name + ".tpc") != null ? name + ".tpc" : name + ".tga"; modelTextures.Add(file); }
                txtTextureResource.Text = String.Join(", ",modelTextures); previewStatus = "Static wireframe · " + previewTriangles.Count + " triangles";
            } catch (Exception error) { previewTriangles.Clear(); previewStatus = error.Message; Report(error); }
            foreach (string warning in appearance.Warnings) rtbOutput.AppendText("Appearance: " + warning + "\r\n"); lblIconPreview.Text = appearance.Icon.Length == 0 ? "Icon unavailable" : appearance.Icon; pnlModelPreview.Invalidate();
        }
        private void ValidateResource()
        {
            CommitPending(); LoadReferences(); RefreshDocument(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear();
            foreach (string warning in references.Validate(Document.Model)) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","UTI","Item / property definitions",warning }));
            RefreshPreview(); foreach (string warning in appearance.Warnings) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","APPEARANCE","BaseItem / variations",warning }));
            var names = new List<string> { "baseitems.2da","itempropdef.2da","iprp_costtable.2da","iprp_paramtable.2da" }; if (ItemEditing.Properties(Document.Model).Any(s => DialogueGraph.Field(Document.Model,s,"UpgradeType") != null)) names.Add("upgrade.2da");
            if (appearance.Model.Length > 0) { names.Add(appearance.Model + ".mdl"); byte[] mdl = Resolve(appearance.Model + ".mdl"); if (mdl.Length >= 4 && BitConverter.ToUInt32(mdl,0) == 0) names.Add(appearance.Model + ".mdx"); } if (appearance.Icon.Length > 0) names.Add(appearance.Icon); names.AddRange(modelTextures);
            foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase)) { bool found = false; string status; try { found = Resolve(name) != null; status = found ? "Found" : "Missing from current resource context"; } catch (Exception error) { status = error.Message; } lvwDependencies.Items.Add(new ListViewItem(new[] { name,Path.GetExtension(name),"Module / local folder / selected game",status })); if (!found) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","DEPENDENCY",name,status + ". Supply it or correct the reference before deployment." })); }
            lvwValidation.Items.Add(new ListViewItem(new[] { "Info","SCOPE","Runtime","Stored values and explicit references checked. Combat, conditional upgrades, inventory generation and shop pricing require game testing." })); tabDiagnostics.SelectedTab = tpgValidation; stlStatus.Text = "Validation complete; review the reported fields and missing resources.";
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null;
            byte[] result; if (resourceCache.TryGetValue(name,out result)) return result;
            result = ResourceResolver?.Invoke(name);
            if (result == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB item-preview resource limit."); result = File.ReadAllBytes(path); } }
            if (result == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) result = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.'));
            if (result != null && result.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB item-preview resource limit.");
            if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (result == null ? 0L : result.Length) <= 128L*1024*1024) resourceCache[name] = result; return result;
        }
        private ModelDocument ReadPreviewModel(string name)
        { byte[] bytes = Resolve(name + ".mdl"); if (bytes == null) throw new FileNotFoundException(name + ".mdl is missing."); return bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0 ? BinaryModel.ReadForInspection(bytes,Resolve(name + ".mdx"),Game == 1) : AsciiModel.Parse(Encoding.UTF8.GetString(bytes),false); }
        private void AppendPreview(ModelDocument model,ModelMatrix4x4 root)
        { for (int i = 0; i < model.NodeCount; i++) { var mesh = model.Nodes[i].Mesh; if (mesh == null || !mesh.Render) continue; if (previewTriangles.Count + mesh.FaceCount > 100000) throw new InvalidDataException("This item exceeds the 100000-face miniature preview limit. Use the Model Editor."); var transform = root * model.GetWorldMatrix(i); var points = mesh.Vertices.Select(transform.TransformPoint).ToArray(); foreach (var face in mesh.Faces) previewTriangles.Add(new[] { points[face.VertexA],points[face.VertexB],points[face.VertexC] }); } }
        private void PaintPreview(object sender,PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (previewTriangles.Count > 0) { double cosine = Math.Cos(previewYaw), sine = Math.Sin(previewYaw); Func<ModelVector3,PointF> project = p => new PointF((float)(p.X*cosine+p.Y*sine),(float)p.Z); var all = previewTriangles.SelectMany(t => t).Select(project).ToArray(); float minX = all.Min(p => p.X), maxX = all.Max(p => p.X), minY = all.Min(p => p.Y), maxY = all.Max(p => p.Y); double scale = Math.Min((pnlModelPreview.Width-20)/Math.Max(.001,maxX-minX),(pnlModelPreview.Height-40)/Math.Max(.001,maxY-minY)); Func<ModelVector3,PointF> screen = p => { var point = project(p); return new PointF((float)(pnlModelPreview.Width/2.0+(point.X-(minX+maxX)/2)*scale),(float)(pnlModelPreview.Height/2.0-10-(point.Y-(minY+maxY)/2)*scale)); }; using (var pen = new Pen(Color.FromArgb(120,160,215),.6f)) foreach (var triangle in previewTriangles) e.Graphics.DrawPolygon(pen,triangle.Select(screen).ToArray()); }
            using (var brush = new SolidBrush(Color.Gainsboro)) e.Graphics.DrawString(previewStatus,Font,brush,new RectangleF(6,previewTriangles.Count > 0 ? pnlModelPreview.Height-27 : 10,pnlModelPreview.Width-12,previewTriangles.Count > 0 ? 27 : pnlModelPreview.Height-15));
        }

    }
}
