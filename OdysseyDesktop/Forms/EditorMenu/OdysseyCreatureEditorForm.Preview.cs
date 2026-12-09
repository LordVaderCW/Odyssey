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
using Odyssey.Classes.Systems.Editor.Creatures;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.Textures;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.ModelSystem.ASCII;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Geometry;
using OdysseyDesktop.Services;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyCreatureEditorForm
    {
        private CreatureReferences references;
        private clsDialogTlk talkTable;
        private CreatureAppearance appearance;
        private readonly Dictionary<string,byte[]> resourceCache = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
        private readonly List<ModelVector3[]> previewTriangles = new List<ModelVector3[]>();
        private string previewStatus = "Press Refresh Preview to resolve the creature's appearance.";
        private double previewYaw = .4;
        private Point? previewDrag;
        public Action<string,byte[],int> OpenReferenceEditor { get; set; }
        private void LoadReferences()
        {
            references?.Dispose(); talkTable?.Dispose(); talkTable = null; resourceCache.Clear(); itemNames.Clear(); appearance = null; previewTriangles.Clear();
            if (session != null && Game >= 0) { string path = session.App.GetGame(Game).DialogTlkPath; if (File.Exists(path)) try { talkTable = new clsDialogTlk(path); } catch (Exception error) { Report(error); } }
            references = new CreatureReferences(Game,Resolve,talkTable);
            bool previous = rendering; rendering = true;
            try { foreach (var table in tables) { table.Key.Items.Clear(); try { foreach (var item in references.Choices(table.Value[0],table.Value[1],table.Value[2] == "1")) table.Key.Items.Add(new Choice { Id = item.ID,Name = item.Name }); } catch (Exception error) { Report(error); } } }
            finally { rendering = previous; } previewStatus = "Refresh Preview: resolve body/head and portrait from the selected game."; pnlModelPreview.Invalidate();
        }
        private byte[] Resolve(string name)
        {
            if (String.IsNullOrEmpty(name) || Path.GetFileName(name) != name || name.IndexOf(':') >= 0) return null;
            byte[] result; if (resourceCache.TryGetValue(name,out result)) return result;
            result = ResourceResolver?.Invoke(name);
            if (result == null && Document != null && !String.IsNullOrEmpty(Document.SourcePath)) { string path = Path.Combine(Path.GetDirectoryName(Document.SourcePath),name); if (File.Exists(path)) { if (new FileInfo(path).Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB creature-preview resource limit."); result = File.ReadAllBytes(path); } }
            if (result == null && session != null && Game >= 0 && session.App.GetGame(Game).IsAvailable) result = session.App.Resources.GetGameResource(Game,Path.GetFileNameWithoutExtension(name),Path.GetExtension(name).TrimStart('.'));
            if (result != null && result.Length > 64L*1024*1024) throw new InvalidDataException(name + " exceeds the 64 MiB creature-preview resource limit.");
            if (resourceCache.Count < 2048 && resourceCache.Values.Sum(v => v == null ? 0L : v.Length) + (result == null ? 0L : result.Length) <= 128L*1024*1024) resourceCache[name] = result; return result;
        }
        private void RefreshOverview()
        {
            var model = Document.Model; lblCreatureName.Text = (references.Localized(Localized("FirstName")) + " " + references.Localized(Localized("LastName"))).Trim(); lblCreatureTag.Text = "Tag: " + DialogueGraph.Get(model,0,"Tag","");
            lblCreatureAppearance.Text = "Appearance: " + references.Name("appearance",CreatureEditing.Number(model,0,"Appearance_Type"),"label",false); lblCreatureFaction.Text = "Faction: " + references.Name("repute",CreatureEditing.Number(model,0,"FactionID"),"label",false);
            long level = CreatureEditing.Entries(model,0,"ClassList").Sum(s => (long)CreatureEditing.Number(model,s,"ClassLevel")); lblCreatureLevel.Text = "Total level: " + level; stlLevel.Text = "Level: " + level; lblCreatureCR.Text = "Challenge rating: " + DialogueGraph.Get(model,0,"ChallengeRating","0");
            if (Document.HasChanges) { previewTriangles.Clear(); previewStatus = "Creature changed. Refresh Preview to resolve its current appearance."; pnlModelPreview.Invalidate(); }
        }
        private void InitializePreview()
        {
            lblPreviewPlaceholder.Visible = false; pnlModelPreview.BackColor = Color.FromArgb(25,29,37); typeof(Control).GetProperty("DoubleBuffered",System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlModelPreview,true,null);
            pnlModelPreview.Paint += PaintPreview; pnlModelPreview.Resize += delegate { pnlModelPreview.Invalidate(); };
            pnlModelPreview.MouseDown += delegate(object sender,MouseEventArgs e) { if (e.Button == MouseButtons.Left) { previewDrag = e.Location; pnlModelPreview.Capture = true; } };
            pnlModelPreview.MouseMove += delegate(object sender,MouseEventArgs e) { if (previewDrag.HasValue) { previewYaw += (e.X-previewDrag.Value.X)*.02; previewDrag = e.Location; pnlModelPreview.Invalidate(); } };
            pnlModelPreview.MouseUp += delegate { previewDrag = null; pnlModelPreview.Capture = false; };
            ttpEditor.SetToolTip(pnlModelPreview,"Static body/head wireframe. Drag to rotate. Preview opens the source model inspector. Weapons, animation, effects and disguise properties are not simulated.");
            var menu = new ContextMenuStrip(components); menu.Items.Add("Inspect body model…",null,delegate { Run(OpenModelPreview); }); menu.Items.Add("Inspect head model…",null,delegate { Run(() => { CommitPending(); appearance = references.Appearance(Document.Model); if (String.IsNullOrEmpty(appearance.HeadModel)) throw new InvalidOperationException("This appearance has no separately resolved head model."); OpenRelated(appearance.HeadModel + ".mdl"); }); }); pnlModelPreview.ContextMenuStrip = menu;
            OpenReferenceEditor = (name,bytes,game) => EmbeddedResourceEditor.Open(this,session,name,bytes,game,true,null,Resolve);
        }
        private void OpenRelated(string name) { CommitPending(); byte[] bytes = Resolve(name); if (bytes == null) throw new FileNotFoundException("Referenced resource not found in the creature's folder, containing module or selected game: " + name); if (session == null) throw new InvalidOperationException("Bind an SDK desktop session to open related editors."); OpenReferenceEditor(name,bytes,Game); }
        private void OpenModelPreview() { CommitPending(); appearance = references.Appearance(Document.Model); if (String.IsNullOrEmpty(appearance.BodyModel)) throw new InvalidOperationException(String.Join(" ",appearance.Warnings)); OpenRelated(appearance.BodyModel + ".mdl"); }
        private ModelDocument ReadPreviewModel(string name)
        { byte[] bytes = Resolve(name + ".mdl"); if (bytes == null) throw new FileNotFoundException(name + ".mdl is missing."); return bytes.Length >= 4 && BitConverter.ToUInt32(bytes,0) == 0 ? BinaryModel.ReadForInspection(bytes,Resolve(name + ".mdx"),Game == 1) : AsciiModel.Parse(Encoding.UTF8.GetString(bytes),false); }
        private void AppendPreview(ModelDocument model,ModelMatrix4x4 root)
        { for (int i = 0; i < model.NodeCount; i++) { var mesh = model.Nodes[i].Mesh; if (mesh == null || !mesh.Render) continue; if (previewTriangles.Count + mesh.FaceCount > 100000) throw new InvalidDataException("This creature exceeds the 100000-face miniature preview limit. Use the Model Editor."); var transform = root * model.GetWorldMatrix(i); var points = mesh.Vertices.Select(transform.TransformPoint).ToArray(); foreach (var face in mesh.Faces) previewTriangles.Add(new[] { points[face.VertexA],points[face.VertexB],points[face.VertexC] }); } }
        private void RefreshPreview()
        {
            previewTriangles.Clear(); picPortrait.Image?.Dispose(); picPortrait.Image = null; appearance = references.Appearance(Document.Model);
            try { string portrait = references.Cell("portraits",CreatureEditing.Number(Document.Model,0,"PortraitId"),"baseresref"); if (portrait.Length > 0) { string name = portrait + ".tpc"; byte[] bytes = Resolve(name); if (bytes == null) { name = portrait + ".tga"; bytes = Resolve(name); } if (bytes != null) picPortrait.Image = TextureCodec.Decode(bytes,name).Faces[0][0].CreateBitmap(); } } catch (Exception ex) { Report(ex); }
            try { if (Game < 0) throw new InvalidOperationException("Choose K1 or K2 before interpreting binary model data."); if (appearance.BodyModel.Length == 0) throw new InvalidOperationException(String.Join(" ",appearance.Warnings)); var body = ReadPreviewModel(appearance.BodyModel); AppendPreview(body,ModelMatrix4x4.Identity); if (appearance.HeadModel.Length > 0) { int hook = body.FindNodeIndex("headhook"); if (hook >= 0) AppendPreview(ReadPreviewModel(appearance.HeadModel),body.GetWorldMatrix(hook)); else rtbOutput.AppendText("Head omitted: body has no headhook attachment. Inspect the head separately.\r\n"); } previewStatus = "Static wireframe · " + previewTriangles.Count + " triangles"; foreach (string warning in appearance.Warnings) rtbOutput.AppendText("Preview: " + warning + "\r\n"); rtbOutput.AppendText("Appearance body: " + appearance.BodyModel + "; head: " + appearance.HeadModel + "; body texture: " + appearance.BodyTexture + "; head texture: " + appearance.HeadTexture + ".\r\nPreview omits equipped weapons/masks, animation, textures, disguise properties and game effects.\r\n"); }
            catch (Exception error) { previewTriangles.Clear(); previewStatus = error.Message; Report(error); } pnlModelPreview.Invalidate();
        }
        private void PaintPreview(object sender,PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (previewTriangles.Count > 0) { double cosine = Math.Cos(previewYaw), sine = Math.Sin(previewYaw); Func<ModelVector3,PointF> project = p => new PointF((float)(p.X*cosine+p.Y*sine),(float)p.Z); var all = previewTriangles.SelectMany(t => t).Select(project).ToArray(); float minX = all.Min(p => p.X), maxX = all.Max(p => p.X), minY = all.Min(p => p.Y), maxY = all.Max(p => p.Y); double scale = Math.Min((pnlModelPreview.Width-20)/Math.Max(.001,maxX-minX),(pnlModelPreview.Height-40)/Math.Max(.001,maxY-minY)); Func<ModelVector3,PointF> screen = p => { var point = project(p); return new PointF((float)(pnlModelPreview.Width/2.0+(point.X-(minX+maxX)/2)*scale),(float)(pnlModelPreview.Height/2.0-10-(point.Y-(minY+maxY)/2)*scale)); }; using (var pen = new Pen(Color.FromArgb(120,160,215),.6f)) foreach (var triangle in previewTriangles) e.Graphics.DrawPolygon(pen,triangle.Select(screen).ToArray()); }
            using (var brush = new SolidBrush(Color.Gainsboro)) e.Graphics.DrawString(previewStatus,Font,brush,new RectangleF(6,previewTriangles.Count > 0 ? pnlModelPreview.Height-27 : 10,pnlModelPreview.Width-12,previewTriangles.Count > 0 ? 27 : pnlModelPreview.Height-15));
        }
        private void ValidateResource()
        {
            CommitPending(); lvwValidation.Items.Clear(); lvwDependencies.Items.Clear(); resourceCache.Clear(); itemNames.Clear();
            foreach (string warning in CreatureEditing.Validate(Document.Model)) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","UTC","Creature",warning }));
            var m = Document.Model; var names = new List<string>(); foreach (string field in CreatureEditing.ScriptFields) { string resref = DialogueGraph.Get(m,0,field,""); if (resref.Length > 0) names.Add(resref + ".ncs"); }
            string conversation = DialogueGraph.Get(m,0,"Conversation",""); if (conversation.Length > 0) names.Add(conversation + ".dlg");
            foreach (int s in CreatureEditing.Entries(m,0,"ItemList")) names.Add(DialogueGraph.Get(m,s,"InventoryRes","") + ".uti"); foreach (int s in CreatureEditing.Entries(m,0,"Equip_ItemList")) names.Add(DialogueGraph.Get(m,s,"EquippedRes","") + ".uti");
            appearance = references.Appearance(m); if (appearance.BodyModel.Length > 0) { names.Add(appearance.BodyModel + ".mdl"); names.Add(appearance.BodyModel + ".mdx"); } if (appearance.HeadModel.Length > 0) { names.Add(appearance.HeadModel + ".mdl"); names.Add(appearance.HeadModel + ".mdx"); }
            foreach (string name in names.Distinct(StringComparer.OrdinalIgnoreCase)) { bool found = false; string status; try { found = Resolve(name) != null; status = found ? "Found" : "Missing from current resource context"; } catch (Exception ex) { status = ex.Message; } lvwDependencies.Items.Add(new ListViewItem(new[] { name,Path.GetExtension(name),"Module / local folder / selected game",status })); if (!found) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","DEPENDENCY",name,status + ". Supply it or correct the reference before deployment." })); }
            foreach (string warning in appearance.Warnings) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","APPEARANCE","Appearance_Type",warning }));
            foreach (string warning in references.ValidateReferences(m)) lvwValidation.Items.Add(new ListViewItem(new[] { "Review","REFERENCE","Game definitions",warning }));
            if (lvwValidation.Items.Count == 0) lvwValidation.Items.Add(new ListViewItem(new[] { "Info","CHECKED","Creature","No issue found by these structural/reference checks. Combat and game runtime behaviour were not tested." }));
            stlStatus.Text = "Validation complete; review the Validation and Dependencies tabs."; tabDiagnostics.SelectedTab = tpgValidation;
        }
    }
}
