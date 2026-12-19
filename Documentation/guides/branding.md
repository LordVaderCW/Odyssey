# Shared Odyssey branding

The supplied artwork is stored unchanged in `Odyssey/Resources/Branding` and
embedded in `Odyssey.dll`. The SDK has no dependency on Windows Forms.

```csharp
using Odyssey.Classes.Global.Application;

// Independent bitmap; the caller owns it and disposes it with its UI control.
var logo = SdkBranding.CreateImage(OdysseyBrandAsset.SdkLogo);
var applicationIcon = SdkBranding.CreateIcon();

// Original PNG bytes are available for other renderers or export.
using (var png = SdkBranding.OpenImage(OdysseyBrandAsset.LipSyncLogo))
{
    // Read/copy the stream here.
}
// Dispose logo and applicationIcon when their owning UI is disposed.
```

`OdysseyBrandAsset.Icon`, `SdkLogo` and `LipSyncLogo` select the three original PNGs.
`OpenIcon()` returns the multi-resolution Windows ICO stream. Each call has
independent ownership; no mutable global bitmap or file handle is shared. Do not
recreate images on every paint or playback tick.

## Project resources

- Desktop and Developer Terminal expose `OdysseyIcon`, `OdysseyIconLogo`,
  `OdysseySDKLogo` and `OdysseyLipSyncLogo` through `Properties/Resources.resx` and
  their generated `Properties.Resources` classes. These resource-manager images
  are shared; clone them if a control will dispose its image. Applications use the
  SDK factory for independently owned copies.
- All three executable projects reference the same ICO for their native Windows
  application icon. The Terminal executable icon is available to Windows shell
  and console hosts; a custom Windows Terminal profile may override its tab icon.
- LipSync also embeds the PNGs as native `RCDATA` resources:
  `IDR_ODYSSEY_ICON_PNG`, `IDR_ODYSSEY_SDK_LOGO`, `IDR_ODYSSEY_LIPSYNC_LOGO`.
  The images are visible under its Visual Studio Resource Files filter.
- Unreal uses `Resources/Icon128.png` for the plugin browser and the shared icon
  for Odyssey tool menus/tabs. Original PNGs and the ICO are in
  `Resources/Branding`. The editor's registered Slate style owns its brushes;
  OdysseyDNA and the asset browser display the SDK wordmark.

LipSync's command toolbar and About dialog display its product logo. Its About
dialog also identifies the SDK. Desktop's start page and About dialog display SDK
branding. Aspect ratios and supplied colors are preserved, including the white
backgrounds in the two wordmarks.

## Updating the artwork

Replace the canonical PNGs, then run `Tools/Branding/Sync-Branding.ps1` and rebuild.
The script derives 16, 20, 24, 32, 40, 48, 64, 128 and 256-pixel ICO entries and
the 128-pixel Unreal plugin icon. It also synchronizes the Unreal resource copies.
Managed `.resx` references point directly at the canonical files.

## Validation and deployment — 19 December 2026

The Release/x86 solution and UE 5.6 Win64 Development plugin builds passed.
The existing desktop suite passed 12,883 assertions, layout/export and interop
checks, plus .NET 4 API compatibility. Eight native suites passed without warnings.
Additional resource verification compared the SDK/native PNG bytes with the source
files, checked every ICO size and executable icon, exercised independent image
disposal, and rendered the Desktop/LipSync shells and About dialogs offscreen.

Evidence is in `Build/Diagnostics/Branding`, `Branding-solution.log`,
`Branding-desktop-tests.log`, `Branding-native.log` and `UnrealBranding`.
Updated applications are installed in `Build/x86`; the preview plugin and packaged
plugin include the new native resources and refreshed managed SDK host. Copies were
hash-verified with previous files backed up under
`Build/Backups/Branding-20261219-013142`. No user application was forcibly closed.
