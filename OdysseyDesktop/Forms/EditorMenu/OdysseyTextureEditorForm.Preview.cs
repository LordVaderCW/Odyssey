// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Editor.Textures;

namespace OdysseyDesktop.Forms.EditorMenu
{
    public partial class OdysseyTextureEditorForm
    {
        private Bitmap display;
        private float zoom;
        private PointF pan;
        private Point dragPoint;
        private bool panning;
        private Color background = Color.DimGray;
        private long[][] histogram;
        private void InitializePreview()
        {
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(pnlPreview, true, null);
            pnlPreview.TabStop = true; pnlPreview.Paint += PaintTexture; pnlPreview.Resize += delegate { pnlPreview.Invalidate(); };
            pnlPreview.MouseDown += delegate(object sender, MouseEventArgs args) { pnlPreview.Focus(); if (args.Button == MouseButtons.Left || args.Button == MouseButtons.Middle) { panning = true; dragPoint = args.Location; pnlPreview.Capture = true; } };
            pnlPreview.MouseUp += delegate { panning = false; pnlPreview.Capture = false; }; pnlPreview.MouseMove += TextureMouseMove; pnlPreview.MouseWheel += delegate(object sender, MouseEventArgs args) { ZoomBy(args.Delta > 0 ? 1.25f : .8f); };
            Wire(() => ZoomBy(1.25f), mnuViewZoomIn); Wire(() => ZoomBy(.8f), mnuViewZoomOut); Wire(() => SetZoom(1), tsbActualSize, mnuViewActualSize, mnuContextActualSize); Wire(() => SetZoom(0), tsbFit, mnuViewFit, mnuContextFit);
            tscZoom.Items.Clear(); tscZoom.Items.AddRange(new object[] { "Fit", "25%", "50%", "100%", "200%", "400%", "800%", "1600%" }); tscZoom.DropDownStyle = ComboBoxStyle.DropDown; tscZoom.SelectedIndexChanged += delegate { if (!rendering) Run(ReadZoom); }; tscZoom.KeyDown += delegate(object sender, KeyEventArgs args) { if (args.KeyCode == Keys.Enter) { Run(ReadZoom); args.SuppressKeyPress = true; } };
            tscMipmap.SelectedIndexChanged += delegate { if (!rendering && texture != null && tscMipmap.SelectedIndex >= 0) SelectLevel(face, tscMipmap.SelectedIndex); };
            tscChannel.Items.Clear(); tscChannel.Items.AddRange(new object[] { "RGBA", "RGB", "Red", "Green", "Blue", "Alpha" }); tscChannel.SelectedIndex = 0; tscChannel.SelectedIndexChanged += delegate { if (!rendering) SetChannel(tscChannel.SelectedIndex); };
            var channels = new[] { mnuChannelsRGBA, mnuChannelsRGB, mnuChannelsRed, mnuChannelsGreen, mnuChannelsBlue, mnuChannelsAlpha }; for (int i = 0; i < channels.Length; i++) { int index = i; Wire(() => SetChannel(index), channels[i]); }
            foreach (var check in new[] { chkRed, chkGreen, chkBlue, chkAlpha, chkChannelGrayscale, chkShowTransparency }) check.CheckedChanged += delegate { if (!rendering) RefreshPreview(); };
            foreach (var check in new[] { chkShowPixelGrid, chkShowTextureBounds, chkSmoothPreview, chkShowPixelInformation }) check.CheckedChanged += delegate { pnlPreviewInformation.Visible = chkShowPixelInformation.Checked; pnlPreview.Invalidate(); };
            foreach (var radio in new[] { rdoBackgroundCheckerboard, rdoBackgroundBlack, rdoBackgroundWhite, rdoBackgroundCustom }) radio.CheckedChanged += delegate { pnlPreview.Invalidate(); };
            Wire(() => { rdoBackgroundCheckerboard.Checked = !rdoBackgroundCheckerboard.Checked; if (!rdoBackgroundCheckerboard.Checked) rdoBackgroundCustom.Checked = true; pnlPreview.Invalidate(); }, tsbCheckerboard, mnuViewCheckerboard); Wire(() => chkShowPixelGrid.Checked = !chkShowPixelGrid.Checked, tsbPixelGrid, mnuViewPixelGrid);
            btnBackgroundColour.Click += delegate { if (dlgBackgroundColour.ShowDialog(this) == DialogResult.OK) { background = dlgBackgroundColour.Color; rdoBackgroundCustom.Checked = true; pnlPreview.Invalidate(); } };
            tscHistogramChannel.SelectedIndex = 0; pnlHistogram.Paint += PaintHistogram; pnlHistogram.Resize += delegate { pnlHistogram.Invalidate(); };
        }
        private void SetChannel(int channel)
        { rendering = true; try { tscChannel.SelectedIndex = channel; chkRed.Checked = channel == 0 || channel == 1 || channel == 2; chkGreen.Checked = channel == 0 || channel == 1 || channel == 3; chkBlue.Checked = channel == 0 || channel == 1 || channel == 4; chkAlpha.Checked = channel == 0 || channel == 5; chkChannelGrayscale.Checked = channel >= 2; } finally { rendering = false; } RefreshPreview(); }
        private void ReadZoom() { if (tscZoom.Text.Equals("Fit", StringComparison.OrdinalIgnoreCase)) SetZoom(0); else { float value; if (!Single.TryParse(tscZoom.Text.TrimEnd('%'), out value) || value < 1 || value > 3200) throw new ArgumentException("Use Fit or a zoom between 1% and 3200%."); SetZoom(value / 100); } }
        private float PreviewScale { get { if (display == null) return 1; return zoom > 0 ? zoom : Math.Max(.01f, Math.Min((pnlPreview.Width - 24f) / display.Width, (pnlPreview.Height - 24f) / display.Height)); } }
        private RectangleF ImageBounds { get { if (display == null) return RectangleF.Empty; float scale = PreviewScale; return new RectangleF((pnlPreview.Width - display.Width * scale) / 2 + pan.X, (pnlPreview.Height - display.Height * scale) / 2 + pan.Y, display.Width * scale, display.Height * scale); } }
        private void SetZoom(float value) { zoom = value; pan = PointF.Empty; rendering = true; tscZoom.Text = value == 0 ? "Fit" : (value * 100).ToString("0") + "%"; rendering = false; pnlPreview.Invalidate(); }
        private void ZoomBy(float factor) { SetZoom(Math.Max(.01f, Math.Min(32, PreviewScale * factor))); }
        private void RefreshPreview()
        {
            DisposePreview(); if (texture == null) { pnlPreview.Invalidate(); return; } var level = texture.Faces[face][mip]; using (var original = level.CreateBitmap()) {
                var filtered = TextureLevel.FromBitmap(original); int selected = (chkRed.Checked ? 1 : 0) + (chkGreen.Checked ? 1 : 0) + (chkBlue.Checked ? 1 : 0);
                for (int i = 0; i < filtered.Pixels.Length; i += 4) { byte b = chkBlue.Checked ? level.Pixels[i] : (byte)0, g = chkGreen.Checked ? level.Pixels[i + 1] : (byte)0, r = chkRed.Checked ? level.Pixels[i + 2] : (byte)0; byte gray = selected == 0 && chkAlpha.Checked ? level.Pixels[i + 3] : selected == 1 ? (byte)(r + g + b) : (byte)((r * 299 + g * 587 + b * 114 + 500) / 1000); filtered.Pixels[i] = chkChannelGrayscale.Checked ? gray : b; filtered.Pixels[i + 1] = chkChannelGrayscale.Checked ? gray : g; filtered.Pixels[i + 2] = chkChannelGrayscale.Checked ? gray : r; filtered.Pixels[i + 3] = chkShowTransparency.Checked && chkAlpha.Checked && !chkChannelGrayscale.Checked ? level.Pixels[i + 3] : (byte)255; }
                display = filtered.CreateBitmap(); picChannelPreview.Image = new Bitmap(display);
            }
            rendering = true; tscMipmap.SelectedIndex = mip; rendering = false; RefreshHistogram(); pnlPreview.Invalidate();
        }
        private void DisposePreview() { if (display != null) { display.Dispose(); display = null; } var old = picChannelPreview.Image; picChannelPreview.Image = null; if (old != null) old.Dispose(); }
        private void PaintTexture(object sender, PaintEventArgs args)
        {
            tsbCheckerboard.Checked = mnuViewCheckerboard.Checked = rdoBackgroundCheckerboard.Checked; tsbPixelGrid.Checked = mnuViewPixelGrid.Checked = chkShowPixelGrid.Checked;
            var graphics = args.Graphics; Color color = rdoBackgroundBlack.Checked ? Color.Black : rdoBackgroundWhite.Checked ? Color.White : background; graphics.Clear(color);
            if (rdoBackgroundCheckerboard.Checked) { graphics.Clear(Color.FromArgb(185, 185, 185)); using (var brush = new SolidBrush(Color.FromArgb(225, 225, 225))) for (int y = 0; y < pnlPreview.Height; y += 16) for (int x = 0; x < pnlPreview.Width; x += 16) if (((x + y) / 16) % 2 == 0) graphics.FillRectangle(brush, x, y, 16, 16); }
            if (display == null) { graphics.DrawString("Open a texture to inspect pixels, mipmaps and TXI metadata.", Font, Brushes.Black, 16, 16); return; }
            RectangleF bounds = ImageBounds; graphics.InterpolationMode = chkSmoothPreview.Checked ? InterpolationMode.HighQualityBilinear : InterpolationMode.NearestNeighbor; graphics.PixelOffsetMode = PixelOffsetMode.Half; graphics.DrawImage(display, bounds, new RectangleF(0, 0, display.Width, display.Height), GraphicsUnit.Pixel);
            if (chkShowPixelGrid.Checked && PreviewScale >= 8) { using (var pen = new Pen(Color.FromArgb(70, Color.Black))) { for (int x = Math.Max(0, (int)(-bounds.Left / PreviewScale)); x <= Math.Min(display.Width, (int)((pnlPreview.Width - bounds.Left) / PreviewScale) + 1); x++) graphics.DrawLine(pen, bounds.Left + x * PreviewScale, Math.Max(0, bounds.Top), bounds.Left + x * PreviewScale, Math.Min(pnlPreview.Height, bounds.Bottom)); for (int y = Math.Max(0, (int)(-bounds.Top / PreviewScale)); y <= Math.Min(display.Height, (int)((pnlPreview.Height - bounds.Top) / PreviewScale) + 1); y++) graphics.DrawLine(pen, Math.Max(0, bounds.Left), bounds.Top + y * PreviewScale, Math.Min(pnlPreview.Width, bounds.Right), bounds.Top + y * PreviewScale); } }
            if (chkShowTextureBounds.Checked) graphics.DrawRectangle(Pens.DodgerBlue, bounds.X, bounds.Y, bounds.Width, bounds.Height); stlZoom.Text = (PreviewScale * 100).ToString("0.#") + "%";
        }
        private void TextureMouseMove(object sender, MouseEventArgs args)
        {
            if (panning) { pan = new PointF(pan.X + args.X - dragPoint.X, pan.Y + args.Y - dragPoint.Y); dragPoint = args.Location; pnlPreview.Invalidate(); }
            if (texture == null || display == null) return; var bounds = ImageBounds; int x = (int)Math.Floor((args.X - bounds.X) / PreviewScale), y = (int)Math.Floor((args.Y - bounds.Y) / PreviewScale);
            if (x < 0 || y < 0 || x >= display.Width || y >= display.Height) { lblPixelPosition.Text = "X: —  Y: —"; lblPixelColour.Text = "Outside texture"; return; }
            byte[] pixels = texture.Faces[face][mip].Pixels; int index = (y * display.Width + x) * 4; lblPixelPosition.Text = "X: " + x + "  Y: " + y; lblPixelColour.Text = "R: " + pixels[index + 2] + " G: " + pixels[index + 1] + " B: " + pixels[index] + " A: " + pixels[index + 3]; pnlPixelColour.BackColor = Color.FromArgb(pixels[index + 2], pixels[index + 1], pixels[index]);
        }
        private void ClearThumbnails() { foreach (var control in flpMipmapPreviews.Controls.Cast<Control>().ToArray()) { var image = control as PictureBox; if (image != null && image.Image != null) image.Image.Dispose(); control.Dispose(); } flpMipmapPreviews.Controls.Clear(); }
        private void RefreshMipmaps()
        {
            if (texture == null) return; bool prior = rendering; rendering = true; try { lvwMipmaps.Items.Clear(); lvwCubeFaces.Items.Clear(); tscMipmap.Items.Clear(); ClearThumbnails(); for (int m = 0; m < texture.MipCount; m++) { var level = texture.Faces[face][m]; tscMipmap.Items.Add("Level " + m); lvwMipmaps.Items.Add(new ListViewItem(new[] { m.ToString(), level.Width.ToString(), level.Height.ToString(), level.Pixels.Length + " decoded", level.SourceOffset < 0 ? "Not indexed" : level.SourceOffset.ToString(), level.Modified ? "Decoded pixels" : "Original payload" }) { Tag = m, Selected = m == mip }); using (var bitmap = level.CreateBitmap()) { var thumbnail = new Bitmap(bitmap, new Size(72, 72)); int selected = m; var preview = new PictureBox { Image = thumbnail, Size = new Size(80, 80), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, Cursor = Cursors.Hand }; ttpEditor.SetToolTip(preview, "Mip " + m + ": " + level.Width + " × " + level.Height); preview.Click += delegate { SelectLevel(face, selected); }; flpMipmapPreviews.Controls.Add(preview); } } tscMipmap.SelectedIndex = mip; if (texture.IsCube) for (int f = 0; f < 6; f++) lvwCubeFaces.Items.Add(new ListViewItem(new[] { "Stored face " + f, texture.Width.ToString(), texture.Height.ToString(), texture.MipCount.ToString(), "Stored orientation" }) { Tag = f, Selected = f == face }); } finally { rendering = prior; }
        }
        private void RefreshHistogram()
        {
            if (texture == null) return; histogram = texture.Histogram(face, mip); int channel = tscHistogramChannel.SelectedIndex;
            long[] values = channel >= 2 ? histogram[channel - 2] : new long[256]; if (channel == 0) for (int i = 0; i < 256; i++) values[i] = histogram[0][i] + histogram[1][i] + histogram[2][i];
            if (channel == 1) { byte[] pixels = texture.Faces[face][mip].Pixels; for (int i = 0; i < pixels.Length; i += 4) values[(pixels[i + 2] * 299 + pixels[i + 1] * 587 + pixels[i] * 114 + 500) / 1000]++; }
            histogram = new[] { values }; long samples = values.Sum(); prgHistogramStatistics.SelectedObject = new { Samples = samples, Mean = samples == 0 ? 0 : values.Select((value, index) => (double)value * index).Sum() / samples, Minimum = Array.FindIndex(values, value => value > 0), Maximum = Array.FindLastIndex(values, value => value > 0), Face = face, Mip = mip }; pnlHistogram.Invalidate();
        }
        private void PaintHistogram(object sender, PaintEventArgs args)
        { args.Graphics.Clear(Color.FromArgb(28, 30, 34)); if (histogram == null) return; var values = histogram[0]; long peak = values.Max(); if (peak == 0) return; float width = pnlHistogram.Width / 256f; for (int i = 0; i < 256; i++) { float height = (float)(values[i] * (double)(pnlHistogram.Height - 8) / peak); args.Graphics.FillRectangle(Brushes.CornflowerBlue, i * width, pnlHistogram.Height - height, Math.Max(1, width), height); } }
    }
}
