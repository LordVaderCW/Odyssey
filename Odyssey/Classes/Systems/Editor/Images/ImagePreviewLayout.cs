using System;
using System.Drawing;

namespace Odyssey.Classes.Systems.Editor.Images
{
    public sealed class ImagePreviewLayout
    {
        #region Constructors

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

        public ImagePreviewMode Mode
        {
            get;
            private set;
        }

        public Size ImageSize
        {
            get;
            private set;
        }

        public Size ViewportSize
        {
            get;
            private set;
        }

        public Size PreviewSize
        {
            get;
            private set;
        }

        public Point PreviewLocation
        {
            get;
            private set;
        }

        public double Zoom
        {
            get;
            private set;
        }

        public double ZoomPercentage
        {
            get
            {
                return this.Zoom * 100.0;
            }
        }

        public Rectangle PreviewBounds
        {
            get
            {
                return new Rectangle(
                    this.PreviewLocation,
                    this.PreviewSize);
            }
        }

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

        public bool RequiresHorizontalScroll
        {
            get
            {
                return this.PreviewSize.Width >
                    this.ViewportSize.Width;
            }
        }

        public bool RequiresVerticalScroll
        {
            get
            {
                return this.PreviewSize.Height >
                    this.ViewportSize.Height;
            }
        }

        public bool RequiresScrolling
        {
            get
            {
                return this.RequiresHorizontalScroll ||
                    this.RequiresVerticalScroll;
            }
        }

        public bool IsActualSize
        {
            get
            {
                return this.PreviewSize ==
                    this.ImageSize;
            }
        }

        public bool IsScaledDown
        {
            get
            {
                return this.Zoom < 1.0;
            }
        }

        public bool IsScaledUp
        {
            get
            {
                return this.Zoom > 1.0;
            }
        }

        #endregion

        #region Information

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

        public override string ToString()
        {
            return this.GetInformation();
        }

        #endregion
    }
}