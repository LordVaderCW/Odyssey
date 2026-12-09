// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Texture;
using Odyssey.Classes.Systems.Editor.Models;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyModelEditorForm
    {
        private sealed class TextureEntry { internal Bitmap Bitmap; internal string Format, Status, Source, Txi; }
        private readonly Dictionary<string, TextureEntry> textures = new Dictionary<string, TextureEntry>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> externalAssets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private sealed class MaterialView { public double Alpha { get; set; } public string Diffuse { get; set; } public string Ambient { get; set; } public bool Render { get; set; } public bool Shadow { get; set; } public bool Lightmapped { get; set; } }
        private void InitializeMaterials()
        {
            ConfigureList(lvwTextures, "Texture", "Usage", "Format", "Resolution", "Source", "Status"); picTexturePreview.SizeMode = PictureBoxSizeMode.Zoom; txtEnvironmentTexture.ReadOnly = true; btnBrowseEnvironment.Text = "…"; lblEnvironmentTexture.Text = "Environment Map (TXI):"; ttpEditor.SetToolTip(btnBrowseEnvironment, "Edit this texture's TXI metadata and save a separate sidecar file."); btnOpenTextureEditor.Text = "Open Texture Editor";
            btnBrowseDiffuse.Click += delegate { Run(() => BrowseTexture(txtDiffuseTexture)); }; btnBrowseLightmap.Click += delegate { Run(() => BrowseTexture(txtLightmapTexture)); }; btnBrowseEnvironment.Click += delegate { Run(EditTextureInfo); };
            btnApplyMaterial.Click += delegate { Run(ApplyMaterial); }; prgMaterialProperties.PropertyValueChanged += delegate { Run(ApplyMaterial); };
            btnOpenTextureEditor.Click += delegate { Run(OpenTexture); }; Wire(OpenTexture, mnuMaterialsOpenTexture); mnuMaterialsOpenTexture.Text = "Open Texture Editor";
            Wire(() => { DisposeTextures(); RefreshMaterials(); pnlViewport.Invalidate(); }, mnuMaterialsResolveTextures);
            Wire(() => { tabInspector.SelectedTab = tpgMaterials; txtDiffuseTexture.Focus(); }, mnuMaterialsAssignTexture);
            Wire(() => { RequireWritable(); string original = txtDiffuseTexture.Text; string replacement = RequestText("Replace texture reference " + original + " in all mesh nodes", original); if (replacement == null) return; ValidateTextureName(replacement); Edit(draft => { for (int i = 0; i < model.NodeCount; i++) if (model.Nodes[i].Mesh != null && String.Equals(model.Nodes[i].Mesh.Bitmap, original, StringComparison.OrdinalIgnoreCase)) draft.SetNodeProperty(i, "bitmap", replacement); }); }, mnuMaterialsReplaceTexture);
            lvwTextures.DoubleClick += delegate { if (lvwTextures.SelectedItems.Count > 0) Run(() => ShowTexture(lvwTextures.SelectedItems[0].Text)); };
        }
        private static void ValidateTextureName(string value) { if (String.IsNullOrWhiteSpace(value) || value.Length > 16 || !Regex.IsMatch(value, @"^[A-Za-z0-9_]+$")) throw new ArgumentException("Use a texture resource name of 1–16 letters, digits or underscores, or NULL."); }
        private TextureEntry Texture(string name)
        {
            if (String.IsNullOrWhiteSpace(name) || name.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return null;
            TextureEntry existing; if (textures.TryGetValue(name, out existing)) return existing; var entry = new TextureEntry { Format = "", Status = "Missing", Source = "", Txi = "" }; textures.Add(name, entry);
            try { if (textures.Count > 128) throw new InvalidOperationException("Texture preview is limited to 128 textures per model.");
                foreach (string extension in new[] { "tga", "tpc", "png", "jpg" }) { string file = name + "." + extension, external; byte[] bytes = externalAssets.TryGetValue(file, out external) ? ReadBounded(external) : ResolveResource(file); if (bytes == null) continue;
                    var image = new clsImageSystem(); image.LoadImageData(bytes, extension, file); if (image.Width > 8192 || image.Height > 8192 || (long)image.Width * image.Height > 16777216 || textures.Values.Where(value => value.Bitmap != null).Sum(value => (long)value.Bitmap.Width * value.Bitmap.Height * 4) + (long)image.Width * image.Height * 4 > 134217728) throw new InvalidDataException("Texture preview exceeds its pixel/memory limit."); entry.Bitmap = image.CreateBitmap(); entry.Format = extension.ToUpperInvariant(); entry.Status = "Decoded"; entry.Source = external ?? "Local/module/game lookup"; entry.Txi = image.ImageInfoText ?? ""; break;
                }
                string txiFile = name + ".txi", txiPath; byte[] txi = externalAssets.TryGetValue(txiFile, out txiPath) ? ReadBounded(txiPath) : ResolveResource(txiFile); if (txi != null) entry.Txi = Encoding.GetEncoding(1252).GetString(txi);
            } catch (Exception error) { entry.Status = error.Message; }
            return entry;
        }
        private byte[] TexturePng(string name) { var texture = Texture(name); if (texture == null || texture.Bitmap == null) return null; using (var stream = new MemoryStream()) { texture.Bitmap.Save(stream, ImageFormat.Png); return stream.ToArray(); } }
        private void DisposeTextures() { picTexturePreview.Image = null; foreach (var entry in textures.Values) if (entry.Bitmap != null) entry.Bitmap.Dispose(); textures.Clear(); }
        private void RefreshMaterials()
        {
            if (model == null) return; bool old = rendering; rendering = true; try { var mesh = selectedNode >= 0 ? model.Nodes[selectedNode].Mesh : null; txtDiffuseTexture.Text = mesh == null ? "" : mesh.Bitmap; txtLightmapTexture.Text = mesh == null ? "" : mesh.Lightmap; var texture = mesh == null ? null : Texture(mesh.Bitmap); picTexturePreview.Image = texture == null ? null : texture.Bitmap; var environment = Regex.Match(texture == null ? "" : texture.Txi, @"(?im)^\s*envmaptexture\s+(\S+)"); txtEnvironmentTexture.Text = environment.Success ? environment.Groups[1].Value : ""; lblTexturePreview.Text = texture == null ? "No diffuse texture" : texture.Status + (texture.Bitmap == null ? "" : " · " + texture.Bitmap.Width + "×" + texture.Bitmap.Height);
                prgMaterialProperties.SelectedObject = mesh == null ? null : new MaterialView { Alpha = mesh.Alpha, Diffuse = V(mesh.Diffuse), Ambient = V(mesh.Ambient), Render = mesh.Render, Shadow = mesh.Shadow, Lightmapped = model.Nodes[selectedNode].Properties.ContainsKey("lightmapped") && model.Nodes[selectedNode].Properties["lightmapped"] == "1" };
                lvwTextures.Items.Clear(); var names = model.Nodes.Where(node => node.Mesh != null).SelectMany(node => new[] { Tuple.Create(node.Mesh.Bitmap, "Diffuse"), Tuple.Create(node.Mesh.Lightmap, "Lightmap") }).Where(item => !String.IsNullOrWhiteSpace(item.Item1) && !item.Item1.Equals("NULL", StringComparison.OrdinalIgnoreCase)).GroupBy(item => item.Item1, StringComparer.OrdinalIgnoreCase);
                foreach (var group in names) { var entry = Texture(group.Key); lvwTextures.Items.Add(new ListViewItem(new[] { group.Key, String.Join(", ", group.Select(item => item.Item2).Distinct()), entry.Format, entry.Bitmap == null ? "" : entry.Bitmap.Width + "×" + entry.Bitmap.Height, entry.Source, entry.Status })); }
            } finally { rendering = old; }
        }
        private void BrowseTexture(TextBox target)
        { RequireWritable(); ofdTexture.Filter = "Texture resources|*.tga;*.tpc;*.png;*.jpg"; if (ofdTexture.ShowDialog(this) != DialogResult.OK) return; string name = Path.GetFileNameWithoutExtension(ofdTexture.FileName); ValidateTextureName(name); externalAssets[Path.GetFileName(ofdTexture.FileName)] = ofdTexture.FileName; target.Text = name; Log("Selected texture " + ofdTexture.FileName + ". Apply Material writes its resource reference; package the texture separately with the mod."); }
        private void ApplyMaterial()
        {
            RequireWritable(); if (SelectedNode().Mesh == null) throw new InvalidOperationException("Select a mesh node."); string diffuse = String.IsNullOrWhiteSpace(txtDiffuseTexture.Text) ? "NULL" : txtDiffuseTexture.Text.Trim(), lightmap = String.IsNullOrWhiteSpace(txtLightmapTexture.Text) ? "NULL" : txtLightmapTexture.Text.Trim(); ValidateTextureName(diffuse); ValidateTextureName(lightmap); var material = (MaterialView)prgMaterialProperties.SelectedObject; if (material.Alpha < 0 || material.Alpha > 1) throw new ArgumentException("Alpha must be between zero and one.");
            Edit(draft => { draft.SetNodeProperty(selectedNode, "bitmap", diffuse); draft.SetNodeLightmap(selectedNode, lightmap, material.Lightmapped); draft.SetNodeProperty(selectedNode, "alpha", F(material.Alpha)); draft.SetNodeProperty(selectedNode, "diffuse", material.Diffuse); draft.SetNodeProperty(selectedNode, "ambient", material.Ambient); draft.SetNodeProperty(selectedNode, "render", material.Render ? "1" : "0"); draft.SetNodeProperty(selectedNode, "shadow", material.Shadow ? "1" : "0"); });
        }
        private void OpenTexture() { ShowTexture(txtDiffuseTexture.Text); }
        private void ShowTexture(string name)
        {
            var entry = Texture(name); if (entry == null || entry.Bitmap == null) throw new InvalidOperationException(entry == null ? "Choose a diffuse texture." : entry.Status);
            string file = name + "." + entry.Format.ToLowerInvariant(), external; byte[] bytes = externalAssets.TryGetValue(file, out external) ? ReadBounded(external) : ResolveResource(file);
            using (var form = new OdysseyTextureEditorForm()) { form.BindSession(session); form.LoadResource(bytes, file, gameIndex, true, entry.Format == "TPC" ? null : Encoding.GetEncoding(1252).GetBytes(entry.Txi)); form.StartPosition = FormStartPosition.CenterParent; form.ShowDialog(this); if (!String.IsNullOrEmpty(form.Document.SourcePath)) { string output = form.Document.SourcePath; if (Path.GetFileNameWithoutExtension(output).Equals(name, StringComparison.OrdinalIgnoreCase)) externalAssets[Path.GetFileName(output)] = output; else Log("Texture saved as " + output + ". Assign its new resource name to use it in this model."); DisposeTextures(); RefreshMaterials(); pnlViewport.Invalidate(); } }
        }
        private void EditTextureInfo()
        {
            RequireWritable(); string name = txtDiffuseTexture.Text; ValidateTextureName(name); var entry = Texture(name); string value = RequestSource("TXI for " + name + " — save a separate texture-sidecar file", entry == null ? "" : entry.Txi); if (value == null) return;
            using (var dialog = new SaveFileDialog { Filter = "Texture information (*.txi)|*.txi", FileName = name + ".txi", OverwritePrompt = true }) { if (dialog.ShowDialog(this) != DialogResult.OK) return; WriteText(dialog.FileName, value); externalAssets[name + ".txi"] = dialog.FileName; DisposeTextures(); RefreshMaterials(); Log("Saved texture metadata separately. Include this TXI beside its texture when packaging."); }
        }
    }
}
