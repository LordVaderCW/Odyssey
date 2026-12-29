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
        LipSyncLogo,
        /// <summary>LipSync application icon, as a PNG.</summary>
        LipSyncIcon,
        /// <summary>DNA application icon, as a PNG.</summary>
        DnaIcon,
        /// <summary>DNA wordmark, as a PNG.</summary>
        DnaLogo,
        /// <summary>Dedicated compact SDK icon, as a PNG.</summary>
        Icon64,
        /// <summary>Dedicated compact LipSync icon, as a PNG.</summary>
        LipSyncIcon64,
        /// <summary>Dedicated compact DNA icon, as a PNG.</summary>
        DnaIcon64,
        /// <summary>Odyssey IDE wordmark, as a PNG.</summary>
        IdeLogo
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
                case OdysseyBrandAsset.LipSyncIcon: return Open("OdysseyLipSyncIcon.png");
                case OdysseyBrandAsset.DnaIcon: return Open("OdysseyDNAIcon.png");
                case OdysseyBrandAsset.DnaLogo: return Open("OdysseyDNALogo.png");
                case OdysseyBrandAsset.Icon64: return Open("OdysseyIcon64.png");
                case OdysseyBrandAsset.LipSyncIcon64: return Open("OdysseyLipSyncIcon64.png");
                case OdysseyBrandAsset.DnaIcon64: return Open("OdysseyDNAIcon64.png");
                case OdysseyBrandAsset.IdeLogo: return Open("OdysseyIDELogo.png");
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
        public static Stream OpenIcon() { return OpenIcon(OdysseyBrandAsset.Icon); }

        /// <summary>Opens a product's multi-resolution Windows icon.</summary>
        public static Stream OpenIcon(OdysseyBrandAsset asset)
        {
            switch (asset)
            {
                case OdysseyBrandAsset.Icon: case OdysseyBrandAsset.Icon64: return Open("Odyssey.ico");
                case OdysseyBrandAsset.LipSyncIcon: case OdysseyBrandAsset.LipSyncIcon64: return Open("OdysseyLipSync.ico");
                case OdysseyBrandAsset.DnaIcon: case OdysseyBrandAsset.DnaIcon64: return Open("OdysseyDNA.ico");
                default: throw new ArgumentOutOfRangeException("asset", "Choose an application icon.");
            }
        }

        /// <summary>Creates an independently owned Windows icon. Dispose it with its owning window.</summary>
        public static Icon CreateIcon()
        { return CreateIcon(OdysseyBrandAsset.Icon); }

        /// <summary>Creates an independently owned product window icon.</summary>
        public static Icon CreateIcon(OdysseyBrandAsset asset)
        {
            using (var stream = OpenIcon(asset))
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
