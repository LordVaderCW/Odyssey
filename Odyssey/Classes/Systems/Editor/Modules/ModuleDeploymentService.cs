// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Odyssey.Classes.Global.Application;
using Odyssey.Classes.Systems.Resources;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Reviewable deployment plan for one previously built MOD; preparation writes nothing.</summary>
    public sealed class ModuleDeploymentPlan
    {
        internal string SourcePath, SourceHash, PreviousHash;
        internal int Game;
        /// <summary>Absolute destination in the configured game's Modules directory.</summary>
        public string DestinationPath { get; internal set; }
        /// <summary>Whether installation will replace and back up an existing MOD.</summary>
        public bool ReplacesExisting { get { return PreviousHash != null; } }
        /// <summary>Console command the player may enter after loading a suitable save.</summary>
        public string WarpCommand { get; internal set; }
    }
    /// <summary>Explicit test deployment with source/destination hash checks and mandatory replacement backups.</summary>
    public static class ModuleDeploymentService
    {
        /// <summary>Checks a successful MOD build and configured game. Honors game-resource protection; never silently disables it.</summary>
        public static ModuleDeploymentPlan Prepare(ModuleBuildResult build, OdysseyGameContext game)
        {
            if (build == null || !build.Success || !Path.GetExtension(build.OutputPath).Equals(".mod", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Test deployment requires a successful MOD build.");
            if (game == null) throw new ArgumentNullException("game"); game.EnsureAvailable(); var artifact = build.Artifacts.FirstOrDefault(a => a.Path.Equals(build.OutputPath, StringComparison.OrdinalIgnoreCase));
            if (build.GameIndex != game.Version) throw new InvalidOperationException("The build targets a different game. Rebuild with the correct target before deployment.");
            if (artifact == null || !File.Exists(artifact.Path) || Hash(File.ReadAllBytes(artifact.Path)) != artifact.SHA256) throw new IOException("The built MOD is missing or changed. Rebuild before deployment.");
            string destination = Path.GetFullPath(Path.Combine(game.ModulesPath, Path.GetFileName(build.OutputPath))); GameInstallationService.EnsureWritableOutput(game.Configuration, destination); NoLinks(destination);
            if (destination.Equals(Path.GetFullPath(artifact.Path), StringComparison.OrdinalIgnoreCase)) throw new IOException("The build output is already the deployment destination. Build outside the installed game.");
            return new ModuleDeploymentPlan { SourcePath = artifact.Path, SourceHash = artifact.SHA256, DestinationPath = destination, PreviousHash = File.Exists(destination) ? Hash(File.ReadAllBytes(destination)) : null, Game = game.Version, WarpCommand = "warp " + Path.GetFileNameWithoutExtension(destination) };
        }
        /// <summary>Installs the reviewed bytes only if the source, destination and selected installation remain unchanged; returns any backup path. Does not launch the game.</summary>
        public static string Install(ModuleDeploymentPlan plan, OdysseyGameContext game)
        {
            if (plan == null || game == null) throw new ArgumentNullException(); game.EnsureAvailable();
            string destination = Path.GetFullPath(Path.Combine(game.ModulesPath, Path.GetFileName(plan.DestinationPath))); if (game.Version != plan.Game || !destination.Equals(plan.DestinationPath, StringComparison.OrdinalIgnoreCase)) throw new IOException("The selected game changed after deployment was prepared.");
            GameInstallationService.EnsureWritableOutput(game.Configuration, destination); NoLinks(destination); byte[] bytes = File.ReadAllBytes(plan.SourcePath); if (Hash(bytes) != plan.SourceHash) throw new IOException("The built MOD changed after deployment was prepared.");
            string previous = File.Exists(destination) ? Hash(File.ReadAllBytes(destination)) : null; if (previous != plan.PreviousHash) throw new IOException("The destination MOD changed after deployment was prepared. Review a new plan.");
            return ResourceFileWriter.Write(destination, bytes, plan.ReplacesExisting, true);
        }
        private static string Hash(byte[] bytes) { using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", ""); }
        private static void NoLinks(string path) { var file = new FileInfo(path); while (file != null) { if ((File.Exists(file.FullName) || Directory.Exists(file.FullName)) && (File.GetAttributes(file.FullName) & FileAttributes.ReparsePoint) != 0) throw new IOException("Deployment path contains a file/directory link: " + file.FullName); file = file.Directory == null ? null : new FileInfo(file.Directory.FullName); } }
    }
}
