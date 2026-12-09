// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.IO;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Prepares a launch of the executable in a configured game installation.</summary>
    public static class GameLaunchService
    {
        /// <summary>Returns the expected executable path without starting the game.</summary>
        public static string GetExecutablePath(OdysseyGameContext game)
        {
            if (game == null) throw new ArgumentNullException("game");
            return game.ExecutablePath;
        }

        /// <summary>Validates availability and returns launch settings. The caller chooses whether to start the process.</summary>
        public static ProcessStartInfo CreateStartInfo(OdysseyGameContext game)
        {
            if (game == null) throw new ArgumentNullException("game");
            var profile = game.Configuration;
            if (profile == null || profile.ValidateBeforeLaunch) game.EnsureAvailable();
            if (profile != null && profile.ValidateBeforeLaunch)
            {
                var report = GameInstallationService.Validate(profile, true);
                if (!report.Passed) throw new InvalidDataException("Installation validation failed: " + String.Join(Environment.NewLine, report.Errors.ToArray()));
            }
            string executable = GetExecutablePath(game);
            if (!File.Exists(executable)) throw new FileNotFoundException("The game executable was not found in the configured installation.", executable);
            if (!Directory.Exists(game.WorkingDirectory)) throw new DirectoryNotFoundException("The game's working directory was not found: " + game.WorkingDirectory);
            return new ProcessStartInfo(executable) { WorkingDirectory = game.WorkingDirectory, Arguments = game.LaunchArguments, UseShellExecute = true };
        }
    }
}
