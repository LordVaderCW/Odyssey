# Motion capture in the Animation Suite

The Animation Suite has three independent capture groups. Selecting a device or opening a video does not start face tracking. Each active source has its own preview; the selected Live Link subject supplies the character's camera performance.

## MetaHuman Motion Capture > Webcam Device

Choose a camera from Windows media-device enumeration, including installed virtual cameras such as OBS Virtual Camera, then choose a supported format. Refresh rescans devices. Start Webcam and Stop Webcam are camera icon buttons. The embedded preview uses the solver's input image without opening a second camera session. Frame Reference Pose captures neutral head translation. Configure LiveLink opens Unreal's Live Link panel for other sources and advanced configuration.

Devices must expose a format supported by Epic's real-time video solver. Unsupported devices remain listed and report their format status.

## Local Desktop Motion Capture

Enable Selected Display and choose a monitor. Labels include the connected monitor's friendly name, Windows display ID, resolution and primary status. Refresh rescans monitors. Switching Selected Display off stops that source and removes its contribution. Start Motion Capture begins capture of the selected desktop composition; Stop Motion Capture releases it.

The preview shows the cropped source. Facial Tracker Overlay switches between the input image and Epic's tracking overlay. Performer Crop uses normalized Left/Top/Right/Bottom bounds. Keep the preview on another monitor or outside the crop to avoid display feedback.

## Video Based Motion Capture

Open a local MP4, AVI, MKV or FLV file (MOV, WMV and M4V are also accepted). The file preview loads independently of face tracking. Scrub the slider or enter Position as SMPTE timecode, then set Scene In and Scene Out. In is inclusive and Out exclusive; the initial range covers the file. Supported fractional rates use drop-frame labels with a semicolon. Invalid or out-of-range timecodes leave the existing range unchanged.

Start Motion Capture auditions the selected scene once. Use Frame Reference Pose while tracking for calibrated head translation. Stop and seek before starting a different scene. The decoder reads video only and does not play audio or fetch URLs.

The decoder samples footage at its reported frame rate. Variable-frame-rate footage is normalized to that rate for a consistent SMPTE frame grid. The live solver may skip frames if it cannot keep up; this is not an offline frame-complete solve.

## Blending and recording

**Expression Control > Blends > Camera Control Blending** contains the camera enable, blend weight and regional face/head channel selection. For an expression layer over dialogue, deselect speech-related regions as appropriate.

**Record animation** contains two subgroups, with icon buttons and tooltips:

- **Combined Animation** records the final composition, stops recording and saves an Animation Sequence.
- **Motion Capture Takes** records a video scene from its in point, records an expression loop from the current source, stops recording and saves an emotion/expression take.

Record video scene from in point restarts the file and waits for the first usable tracked frame. The take starts at zero; missing initial tracking is omitted. Loss of tracking stops recording and retains the partial take. Existing five-minute/two-million-key limits and the 250 ms gap limit still apply. Restarting the solver resets neutral head calibration.

Saved takes appear under Content/Odyssey/Animations. Camera blend controls the live composition; source takes retain their selected channels at their original strengths.

The bottom controls are Use Head Motion?, Use Matching Head Motion Loop?, Reset Headmotion., Limit Speech Influence?, Link LipSync Time? and Clear All.

## Runtime and packaging

Windows display capture uses GDI. File preview and broad container/codec support use separate hidden FFmpeg/ffprobe processes. `Unreal/StageVideoRuntime.ps1` stages a standalone Windows build under `Binaries/ThirdParty/FFmpeg`; `BuildPlugin.ps1` invokes it and the plugin packaging filter includes that directory. Use `-FFmpegDirectory` to select the build; otherwise staging resolves FFmpeg from PATH. Exact version and licence output accompany the binaries. Redistributors must supply the corresponding source and notices required by their chosen FFmpeg build.

At runtime the plugin prefers its bundled tools, then the editor directory and PATH. If tools are absent, metadata/preview reports an actionable error; the lower-level reader retains the Windows Media Foundation fallback for existing callers. A particular file must still contain a decodable video codec.

Crops must be at least 64 pixels per side. Files are limited to 8192 pixels per side and 24 hours. Input is reduced with aspect ratio preserved to at most 1280 pixels on the longest side. Decode and seek work runs outside the game thread; cancellation terminates owned decoder processes. Only one solver frame is queued. Disconnected displays, stale tracking and removed sources release their contribution.

## Validation

Run `Unreal/TestDNAProject.ps1 -TestFilter Odyssey.DNA.VideoPerformance` against the built plugin. Tests cover SMPTE round trips and drop-frame boundaries, crop and input validation, synthetic AVI/MP4/MKV/FLV decoding, exact scene endpoints, frame rates, preview seeks, cancellation and no automatic tracking. No network footage or camera capture is needed. Actual camera preview, desktop rendering and face-solving quality require a normal GPU-enabled editor and a usable face in the selected source.
