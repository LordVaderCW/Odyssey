// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Usage: sdk run "Demos\InspectMod.cs" ["Game-root" "K2/MOD/Sao/Rhen Var/mod.xml"]
// With no arguments, inspect the local community example copied alongside the host.
if (args.Length != 0 && args.Length != 2)
    throw new ArgumentException("Supply a Game root and a manifest path relative to it, or no arguments for Rhen Var.");
ModWorkspace workspace = args.Length == 0 ? session.App.Context.Mods : new ModWorkspace(args[0]);
string relative = args.Length == 0 ? "K2/MOD/Sao/Rhen Var/mod.xml" : args[1];
ModManifest manifest = workspace.LoadManifest(Path.Combine(workspace.RootDirectory, relative));
workspace.VerifyFiles(manifest);
Console.WriteLine(manifest.Game + "/" + manifest.ModType + "/" + manifest.Author + "/" + manifest.Name);
Console.WriteLine(manifest.Description);
foreach (ModFile file in manifest.Files)
{
    Console.WriteLine(file.Path + " | " + file.Role + " | " + file.Size + " bytes | SHA-256 " + file.Sha256);
    if (String.Equals(Path.GetExtension(file.Path), ".mod", StringComparison.OrdinalIgnoreCase))
        using (clsERF module = new clsERF(workspace.GetAssetPath(manifest, file.Path)))
            Console.WriteLine("  Module archive: " + module.FileType.Trim() + " " + module.Version.Trim() + ", " + module.EntryCount + " resources");
}
Console.WriteLine("Verified " + manifest.Files.Count + " files. No assets were changed; this is not an in-game crash diagnosis.");
