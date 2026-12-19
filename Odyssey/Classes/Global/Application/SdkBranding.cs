// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Original Odyssey artwork embedded in the SDK assembly.</summary>
    public enum OdysseyBrandAsset
    {
        /// <summary>Square solution and plugin icon, as a PNG.</summary>
        Icon,
        /// <summary>Odyssey SDK wordmark, as a PNG.</summary>
        SdkLogo,
        /// <summary>Odyssey LipSync wordmark, as a PNG.</summary>
        LipSyncLogo
    }

    /// <summary>Brand resources available without loose files or a desktop UI dependency.</summary>
    public static class SdkBranding
    {
        /// <summary>Opens the original PNG. The caller owns and must dispose the returned stream.</summary>
        public static Stream OpenImage(OdysseyBrandAsset asset)
        {
            switch (asset)
            {
                case OdysseyBrandAsset.Icon: return Open("OdysseyIconLogo.png");
                case OdysseyBrandAsset.SdkLogo: return Open("OdysseySDKLogo.png");
                case OdysseyBrandAsset.LipSyncLogo: return Open("OdysseyLipSyncLogo.png");
                default: throw new ArgumentOutOfRangeException("asset");
            }
        }

        /// <summary>Creates a detached bitmap. Each caller owns and must dispose its own copy.</summary>
        public static Bitmap CreateImage(OdysseyBrandAsset asset)
        {
            using (var stream = OpenImage(asset))
            using (var image = Image.FromStream(stream)) return new Bitmap(image);
        }

        /// <summary>Opens the multi-resolution Windows icon. The caller must dispose the stream.</summary>
        public static Stream OpenIcon() { return Open("Odyssey.ico"); }

        /// <summary>Creates an independently owned Windows icon. Dispose it with its owning window.</summary>
        public static Icon CreateIcon()
        {
            using (var stream = OpenIcon())
            using (var icon = new Icon(stream, 32, 32)) return (Icon)icon.Clone();
        }

        private static Stream Open(string name)
        {
            var stream = typeof(SdkBranding).Assembly.GetManifestResourceStream("Odyssey.Branding." + name);
            if (stream == null) throw new InvalidOperationException("Missing SDK brand resource: " + name);
            return stream;
        }
    }
}
