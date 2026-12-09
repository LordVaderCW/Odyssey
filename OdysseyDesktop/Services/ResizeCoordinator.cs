// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace OdysseyDesktop.Services
{
    /// <summary>Defers window layout until an interactive resize ends.</summary>
    internal static class ResizeCoordinator
    {
        private static readonly ConditionalWeakTable<Form, LayoutSuspension> Windows =
            new ConditionalWeakTable<Form, LayoutSuspension>();

        internal static void Attach(Form form)
        {
            if (!form.IsDisposed) Windows.GetValue(form, window => new LayoutSuspension(window));
        }

        /// <summary>Reuses a preview while its bounds change, then renders at the final size.</summary>
        internal static void AttachPreview(Control preview, Action render)
        {
            new PreviewResize(preview, render);
        }

        private sealed class LayoutSuspension : IDisposable
        {
            private readonly Form form;
            private bool suspended, disposed;

            internal LayoutSuspension(Form form)
            {
                this.form = form;
                form.ResizeBegin += Begin;
                form.ResizeEnd += End;
                form.SizeChanged += SizeChanged;
                form.VisibleChanged += VisibilityChanged;
                form.HandleDestroyed += HandleDestroyed;
                form.Disposed += FormDisposed;
            }

            private void Begin(object sender, EventArgs e)
            {
                if (suspended || disposed || !form.Visible || form.WindowState != FormWindowState.Normal) return;
                // Keep docked/anchored controls at their existing bounds throughout the drag.
                // Windows can still paint exposed content without resizing the control tree.
                suspended = true;
                form.SuspendLayout();
            }

            private void SizeChanged(object sender, EventArgs e)
            {
                if (suspended && form.WindowState != FormWindowState.Normal) Finish(true);
            }

            private void End(object sender, EventArgs e) { Finish(true); }
            private void VisibilityChanged(object sender, EventArgs e) { if (!form.Visible) Finish(true); }
            private void HandleDestroyed(object sender, EventArgs e) { Finish(false); }

            private void Finish(bool performLayout)
            {
                if (!suspended) return;
                suspended = false;
                if (!form.IsDisposed) form.ResumeLayout(performLayout);
            }

            private void FormDisposed(object sender, EventArgs e) { Dispose(); }
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                Finish(false);
                form.ResizeBegin -= Begin;
                form.ResizeEnd -= End;
                form.SizeChanged -= SizeChanged;
                form.VisibleChanged -= VisibilityChanged;
                form.HandleDestroyed -= HandleDestroyed;
                form.Disposed -= FormDisposed;
            }
        }

        private sealed class PreviewResize : IDisposable
        {
            private readonly Control preview;
            private readonly Form form;
            private readonly Action render;
            private readonly Timer timer = new Timer { Interval = 120 };
            private bool pending, disposed;

            internal PreviewResize(Control preview, Action render)
            {
                this.preview = preview;
                this.render = render;
                form = preview.FindForm();
                preview.Resize += Changed;
                preview.VisibleChanged += VisibilityChanged;
                preview.Disposed += PreviewDisposed;
                if (form != null) form.ResizeEnd += End;
                timer.Tick += Flush;
            }

            private void Changed(object sender, EventArgs e)
            {
                pending = true;
                preview.Invalidate();
                timer.Stop();
                if (preview.Visible) timer.Start();
            }

            private void VisibilityChanged(object sender, EventArgs e)
            {
                timer.Stop();
                if (pending && preview.Visible) timer.Start();
            }

            private void End(object sender, EventArgs e)
            {
                // The form's remaining ResizeEnd handlers must finish layout first.
                if (!disposed && form.IsHandleCreated && !form.Disposing)
                    form.BeginInvoke(new Action(() => { if (!disposed) Flush(this, EventArgs.Empty); }));
            }

            private void Flush(object sender, EventArgs e)
            {
                timer.Stop();
                if (disposed || !pending || !preview.Visible) return;
                pending = false;
                render();
            }

            private void PreviewDisposed(object sender, EventArgs e) { Dispose(); }
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                timer.Dispose();
                preview.Resize -= Changed;
                preview.VisibleChanged -= VisibilityChanged;
                preview.Disposed -= PreviewDisposed;
                if (form != null) form.ResizeEnd -= End;
            }
        }
    }
}
