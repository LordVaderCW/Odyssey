// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;

namespace Odyssey.Classes.Systems.Editor.Textures
{
    // Deterministic bounding-box BC1/BC3 encoder. Intended for basic editing, not optimal production compression.
    internal static class TextureDxtEncoder
    {
        internal static byte[] Encode(byte[] pixels, int width, int height, bool alpha)
        {
            using (var stream = new MemoryStream()) using (var writer = new BinaryWriter(stream)) {
                var block = new byte[64];
                for (int by = 0; by < height; by += 4) for (int bx = 0; bx < width; bx += 4) {
                    for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) Buffer.BlockCopy(pixels, (Math.Min(height - 1, by + y) * width + Math.Min(width - 1, bx + x)) * 4, block, (y * 4 + x) * 4, 4);
                    if (alpha) WriteAlpha(writer, block);
                    int[] min = { 255, 255, 255 }, max = { 0, 0, 0 }; bool transparent = false;
                    for (int p = 0; p < 16; p++) { if (!alpha && block[p * 4 + 3] < 128) { transparent = true; continue; } for (int c = 0; c < 3; c++) { min[c] = Math.Min(min[c], block[p * 4 + c]); max[c] = Math.Max(max[c], block[p * 4 + c]); } }
                    ushort c0 = Pack(max), c1 = Pack(min); if (transparent) { if (c0 > c1) { ushort swap = c0; c0 = c1; c1 = swap; } } else { if (c0 <= c1) { if (c0 < 65535) c0 = (ushort)(c1 + 1); else c1 = (ushort)(c0 - 1); } }
                    int[][] colors = { Unpack(c0), Unpack(c1), new int[3], new int[3] }; for (int c = 0; c < 3; c++) { colors[2][c] = transparent ? (colors[0][c] + colors[1][c]) / 2 : (2 * colors[0][c] + colors[1][c]) / 3; colors[3][c] = transparent ? 0 : (colors[0][c] + 2 * colors[1][c]) / 3; }
                    uint indices = 0; for (int p = 0; p < 16; p++) { int best = 0, error = Int32.MaxValue; if (transparent && block[p * 4 + 3] < 128) best = 3; else for (int k = 0; k < (transparent ? 3 : 4); k++) { int difference = 0; for (int c = 0; c < 3; c++) { int d = block[p * 4 + c] - colors[k][c]; difference += d * d; } if (difference < error) { error = difference; best = k; } } indices |= (uint)best << (p * 2); }
                    writer.Write(c0); writer.Write(c1); writer.Write(indices);
                } return stream.ToArray();
            }
        }
        private static ushort Pack(int[] bgr) { return (ushort)(((bgr[2] * 31 + 127) / 255 << 11) | ((bgr[1] * 63 + 127) / 255 << 5) | ((bgr[0] * 31 + 127) / 255)); }
        private static int[] Unpack(ushort value) { int r = value >> 11, g = (value >> 5) & 63, b = value & 31; return new[] { (b << 3) | (b >> 2), (g << 2) | (g >> 4), (r << 3) | (r >> 2) }; }
        private static void WriteAlpha(BinaryWriter writer, byte[] block)
        {
            byte low = 255, high = 0; for (int p = 0; p < 16; p++) { low = Math.Min(low, block[p * 4 + 3]); high = Math.Max(high, block[p * 4 + 3]); }
            var values = new int[8]; values[0] = high; values[1] = low; if (high > low) for (int i = 1; i <= 6; i++) values[i + 1] = ((7 - i) * high + i * low) / 7; else { for (int i = 1; i <= 4; i++) values[i + 1] = ((5 - i) * high + i * low) / 5; values[6] = 0; values[7] = 255; }
            ulong indices = 0; for (int p = 0; p < 16; p++) { int best = 0, error = 256; for (int k = 0; k < 8; k++) { int d = Math.Abs(block[p * 4 + 3] - values[k]); if (d < error) { error = d; best = k; } } indices |= (ulong)best << (p * 3); }
            writer.Write(high); writer.Write(low); for (int i = 0; i < 6; i++) writer.Write((byte)(indices >> (i * 8)));
        }
    }
}
