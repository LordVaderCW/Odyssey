// Odyssey SDK: ImagePreviewLayout.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Drawing;

namespace Odyssey.Classes.Systems.Editor.Images
{
    /// <summary>Provides image preview layout functionality in the Odyssey.Classes.Systems.Editor.Images namespace.</summary>
    public sealed class ImagePreviewLayout
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ImagePreviewLayout</c>.</summary>
        /// <param name="mode">The mode value.</param>
        /// <param name="imageSize">The image size value.</param>
        /// <param name="viewportSize">The viewport size value.</param>
        /// <param name="previewSize">The preview size value.</param>
        /// <param name="previewLocation">The preview location value.</param>
        /// <param name="zoom">The zoom value.</param>
        public ImagePreviewLayout(
            ImagePreviewMode mode,
            Size imageSize,
            Size viewportSize,
            Size previewSize,
            Point previewLocation,
            double zoom)
        {
            this.Mode = mode;
            this.ImageSize = imageSize;
            this.ViewportSize = viewportSize;
            this.PreviewSize = previewSize;
            this.PreviewLocation = previewLocation;
            this.Zoom = zoom;
        }

        #endregion

        #region Properties

        /// <summary>Gets the mode.</summary>
        public ImagePreviewMode Mode
        {
            get;
            private set;
        }

        /// <summary>Gets the image size.</summary>
        public Size ImageSize
        {
            get;
            private set;
        }

        /// <summary>Gets the viewport size.</summary>
        public Size ViewportSize
        {
            get;
            private set;
        }

        /// <summary>Gets the preview size.</summary>
        public Size PreviewSize
        {
            get;
            private set;
        }

        /// <summary>Gets the preview location.</summary>
        public Point PreviewLocation
        {
            get;
            private set;
        }

        /// <summary>Gets the zoom.</summary>
        public double Zoom
        {
            get;
            private set;
        }

        /// <summary>Gets the zoom percentage.</summary>
        public double ZoomPercentage
        {
            get
            {
                return this.Zoom * 100.0;
            }
        }

        /// <summary>Gets the preview bounds.</summary>
        public Rectangle PreviewBounds
        {
            get
            {
                return new Rectangle(
                    this.PreviewLocation,
                    this.PreviewSize);
            }
        }

        /// <summary>Gets the scroll area size.</summary>
        public Size ScrollAreaSize
        {
            get
            {
                return new Size(
                    Math.Max(
                        this.ViewportSize.Width,
                        this.PreviewSize.Width),
                    Math.Max(
                        this.ViewportSize.Height,
                        this.PreviewSize.Height));
            }
        }

        /// <summary>Gets the requires horizontal scroll.</summary>
        public bool RequiresHorizontalScroll
        {
            get
            {
                return this.PreviewSize.Width >
                    this.ViewportSize.Width;
            }
        }

        /// <summary>Gets the requires vertical scroll.</summary>
        public bool RequiresVerticalScroll
        {
            get
            {
                return this.PreviewSize.Height >
                    this.ViewportSize.Height;
            }
        }

        /// <summary>Gets the requires scrolling.</summary>
        public bool RequiresScrolling
        {
            get
            {
                return this.RequiresHorizontalScroll ||
                    this.RequiresVerticalScroll;
            }
        }

        /// <summary>Gets whether the actual size condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsActualSize
        {
            get
            {
                return this.PreviewSize ==
                    this.ImageSize;
            }
        }

        /// <summary>Gets whether the scaled down condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsScaledDown
        {
            get
            {
                return this.Zoom < 1.0;
            }
        }

        /// <summary>Gets whether the scaled up condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsScaledUp
        {
            get
            {
                return this.Zoom > 1.0;
            }
        }

        #endregion

        #region Information

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetInformation()
        {
            return string.Format(
                "Preview mode: {0}\r\n" +
                "Image size: {1} x {2}\r\n" +
                "Viewport size: {3} x {4}\r\n" +
                "Preview size: {5} x {6}\r\n" +
                "Preview position: {7}, {8}\r\n" +
                "Zoom: {9:0.00}%\r\n" +
                "Horizontal scrolling: {10}\r\n" +
                "Vertical scrolling: {11}",
                this.Mode,
                this.ImageSize.Width,
                this.ImageSize.Height,
                this.ViewportSize.Width,
                this.ViewportSize.Height,
                this.PreviewSize.Width,
                this.PreviewSize.Height,
                this.PreviewLocation.X,
                this.PreviewLocation.Y,
                this.ZoomPercentage,
                this.RequiresHorizontalScroll,
                this.RequiresVerticalScroll);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>this.GetInformation()</c>.</returns>
        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion
    }
}