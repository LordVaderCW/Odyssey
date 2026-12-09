// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.Windows.Forms;
using Odyssey.Classes.Global.Application;

namespace OdysseyDesktop.Services
{
    internal static class DesktopGameLauncher
    {
        // Launch settings and validation belong to the SDK; window state belongs to the desktop host.
        public static int Launch(OdysseyGameContext game, Form owner)
        {
            var info = GameLaunchService.CreateStartInfo(game);
            var profile = game.Configuration;
            var process = Process.Start(info);
            if (process == null) throw new InvalidOperationException("The game did not return a process handle.");
            int id = process.Id;
            var previous = owner.WindowState;
            if (profile != null && profile.MinimiseOnLaunch) owner.WindowState = FormWindowState.Minimized;
            if (profile == null || !profile.MonitorGameProcess) { process.Dispose(); return id; }
            EventHandler disposed = null;
            disposed = delegate { process.Dispose(); };
            owner.Disposed += disposed;
            process.Exited += delegate {
                if (owner.IsDisposed || !owner.IsHandleCreated) return;
                try { owner.BeginInvoke(new Action(delegate {
                    owner.Disposed -= disposed;
                    if (profile.RestoreOnExit && !owner.IsDisposed) { owner.WindowState = previous; owner.Activate(); }
                    process.Dispose();
                })); } catch (InvalidOperationException) { }
            };
            process.EnableRaisingEvents = true;
            return id;
        }
    }
}
