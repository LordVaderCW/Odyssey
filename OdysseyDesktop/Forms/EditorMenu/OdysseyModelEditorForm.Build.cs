// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Models;
using Odyssey.Classes.Systems.ModelSystem;
using Odyssey.Classes.Systems.ModelSystem.Binary;
using Odyssey.Classes.Systems.ModelSystem.Export;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm
    {
        public ModelConversionResult LastConversion { get; private set; }
        private void ConversionSettings()
        {
            if (Busy) throw new InvalidOperationException("Wait for the active conversion."); if (session == null) throw new InvalidOperationException("Bind the SDK session first.");
            using (var form = new Form { Text = "MDLOps conversion settings", Size = new Size(620, 330), StartPosition = FormStartPosition.CenterParent }) { var profile = new ModelConversionProfile { Executable = ConversionProfile.Executable, TimeoutSeconds = ConversionProfile.TimeoutSeconds }; var grid = new PropertyGrid { Dock = DockStyle.Fill, SelectedObject = profile }; var save = new Button { Dock = DockStyle.Bottom, Height = 32, Text = "Save settings", DialogResult = DialogResult.OK }; form.Controls.Add(grid); form.Controls.Add(save); if (form.ShowDialog(this) == DialogResult.OK) { if (profile.TimeoutSeconds < 1 || profile.TimeoutSeconds > 3600) throw new ArgumentException("Use a timeout between 1 and 3600 seconds."); string path = Path.Combine(Path.GetDirectoryName(session.SettingsPath), "model-conversion.xml"); session.EnsureWritableOutput(path); profile.Save(path); ConversionProfile = profile; } }
        }
        private void StartConversion(bool decompile)
        { if (Busy) throw new InvalidOperationException("A model conversion is already running."); if (decompile && Document != null || !decompile && Document == null) throw new InvalidOperationException(decompile ? "Open a binary MDL/MDX pair to decompile." : "Open model source to compile."); CommitClassification(); CurrentOperation = ConvertAsync(decompile); }
        private async Task ConvertAsync(bool decompile)
        {
            conversionCancel = new CancellationTokenSource(); UpdateState();
            try {
                if (session == null) throw new InvalidOperationException("Bind the SDK session before conversion."); int game = gameIndex; byte[] input = decompile ? (byte[])binaryMdl.Clone() : Document.GetBytes(), companion = decompile ? (byte[])binaryMdx.Clone() : null;
                string name = model.Name; ModelSourceEdit.Identifier(name); var dependencies = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase); string super = model.Supermodel; var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { name };
                for (int depth = 0; !String.IsNullOrWhiteSpace(super) && !super.Equals("NULL", StringComparison.OrdinalIgnoreCase); depth++) { ModelSourceEdit.Identifier(super); if (depth >= 32 || !visited.Add(super)) throw new InvalidDataException("Cyclic or excessive supermodel chain."); byte[] mdl = ResolveResource(super + ".mdl"), mdx = ResolveResource(super + ".mdx"); if (mdl == null || mdx == null) throw new FileNotFoundException("Missing binary supermodel pair: " + super + ".mdl/.mdx. Supply it beside the source or in the selected game."); dependencies.Add(super + ".mdl", mdl); dependencies.Add(super + ".mdx", mdx); super = BinaryModel.ReadForInspection(mdl, mdx, game == 1).Supermodel; }
                string root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ModelBuilds"); session.EnsureWritableOutput(Path.Combine(root, "conversion.log")); var profile = new ModelConversionProfile { Executable = ConversionProfile.Executable, TimeoutSeconds = ConversionProfile.TimeoutSeconds }; var cancel = conversionCancel.Token;
                var result = await Task.Run(() => ModelConversionService.Convert(profile, input, companion, name, game, root, dependencies, cancel)); LastConversion = result; Log(result.Log); Log("Conversion evidence: " + result.DirectoryPath);
                if (result.Success && decompile) { // This is a separate source document; original binary buffers remain on disk/in their archive.
                    SetSource(ModelSourceDocument.LoadFile(result.ModelPath, game, false)); Log("Opened decompiled source. Save As chooses its workspace location; Compile creates a separate binary pair.");
                } else if (result.Success) Log("Built MDL: " + result.ModelPath + Environment.NewLine + "Built MDX: " + result.MdxPath + Environment.NewLine + "The source and game installation were not overwritten.");
                stlStatus.Text = result.Cancelled ? "Conversion cancelled." : result.Success ? "Model conversion completed; inspect output and test in game." : "Model conversion failed; see Output.";
            } catch (Exception error) { Report(error); }
            finally { conversionCancel.Dispose(); conversionCancel = null; UpdateState(); }
        }
        private void ValidateModel()
        {
            lvwValidation.Items.Clear(); try { model.Validate(); lvwValidation.Items.Add(new ListViewItem(new[] { "Checked", "Supported geometry indices, hierarchy and preview animation channels." })); } catch (Exception error) { lvwValidation.Items.Add(new ListViewItem(new[] { "Error", error.Message })); }
            foreach (string warning in model.Warnings.Distinct()) lvwValidation.Items.Add(new ListViewItem(new[] { "Preview limitation", warning }));
            lvwValidation.Items.Add(new ListViewItem(new[] { "Not checked", "Game runtime, effects and unsupported controllers require compilation and in-game testing. Source blocks are preserved even when preview cannot evaluate them." }));
            if (Document != null) foreach (var node in model.Nodes.Where(node => node.Mesh != null)) { int degenerate = node.Mesh.Faces.Count(face => face.IsDegenerate || Odyssey.Classes.Global.Shared.MathFunctions.ModelVector3.Cross(node.Mesh.Vertices[face.VertexB] - node.Mesh.Vertices[face.VertexA], node.Mesh.Vertices[face.VertexC] - node.Mesh.Vertices[face.VertexA]).LengthSquared < 1e-18); if (degenerate > 0) lvwValidation.Items.Add(new ListViewItem(new[] { "Warning", node.Name + ": " + degenerate + " zero-area triangles." })); }
            tabDiagnostics.SelectedTab = tpgValidation;
        }
        private void Dependencies()
        { Log("Dependencies for " + resourceName + ":"); if (model.HasSupermodel) Log("Supermodel " + model.Supermodel + ": " + (ResolveResource(model.Supermodel + ".mdl") == null ? "missing MDL" : "MDL found") + ", " + (ResolveResource(model.Supermodel + ".mdx") == null ? "missing MDX" : "MDX found")); RefreshMaterials(); foreach (ListViewItem item in lvwTextures.Items) Log(String.Join(" | ", item.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(part => part.Text))); Log("This list covers supported material/supermodel references. Inspect specialized source properties for additional dependencies."); tabDiagnostics.SelectedTab = tpgOutput; }
        private void Statistics() { Log(model.NodeCount + " nodes, " + model.MeshCount + " meshes, " + model.VertexCount + " vertices, " + model.FaceCount + " triangles, " + model.AnimationCount + " local preview clips."); tabDiagnostics.SelectedTab = tpgOutput; }
        private void ExportReport() { ValidateModel(); if (sfdValidationReport.ShowDialog(this) == DialogResult.OK) WriteText(sfdValidationReport.FileName, resourceName + Environment.NewLine + String.Join(Environment.NewLine, lvwValidation.Items.Cast<ListViewItem>().Select(row => row.Text + ": " + row.SubItems[1].Text))); }
        private void ExportModel()
        {
            sfdExportModel.Filter = Document == null ? "glTF preview (*.gltf)|*.gltf" : "glTF preview (*.gltf)|*.gltf|ASCII source (*.ascii)|*.ascii"; sfdExportModel.FileName = model.Name + ".gltf"; if (sfdExportModel.ShowDialog(this) != DialogResult.OK) return;
            if (Path.GetExtension(sfdExportModel.FileName).Equals(".ascii", StringComparison.OrdinalIgnoreCase) && Document != null) { session.EnsureWritableOutput(sfdExportModel.FileName); Odyssey.Classes.Systems.Resources.ResourceFileWriter.Write(sfdExportModel.FileName, Document.GetBytes(), true, true); return; }
            if (!ConfirmAction("Export the SDK preview as glTF? Unsupported controllers, particles and game material effects cannot be represented by this preview. Keep the original MDL/MDX or ASCII source.")) return;
            var exporter = new clsGLTFExporter(); WriteText(sfdExportModel.FileName, exporter.Export(model, TexturePng)); Log("Exported preview glTF; the original source remains unchanged.");
        }
    }
}
