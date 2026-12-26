# Video performance and emotion takes

Open **OdysseyDNA > Animation Suite > MetaHuman camera > Video performance / emotion takes**. This Windows editor module feeds display pixels or a local video scene into the installed MetaHuman real-time face solver. The monitor shows the actual solver tracker overlay on the video. Its solved face and head channels use OdysseyDNA's existing camera blend, region masks, animation graph, expression-loop recorder, and native Animation Sequence export.

## Display or live stream

1. Choose **Selected display**, then an explicit display device. Refresh displays after connecting or rearranging monitors. Enumeration does not start capture.
2. Play the performance in your video player or browser on that display. Keep OdysseyDNA's monitor on another display, or crop it out, to avoid video feedback.
3. Set normalized crop bounds: Left/Top `0`, Right/Bottom `1` captures the whole display. For example, Left `0.5` isolates the right half. Frame one performer; the solver does not identify or follow a chosen actor across cuts.
4. Choose **Start tracking**. The preview shows the cropped source with facial tracking markers. Disable **Show facial curve tracker overlay** to see the input image. Tracking status reports whether a face is usable and the solver's confidence.
5. Choose facial regions and optional head rotation/position below the source controls. For an emotion-only layer over existing dialogue, deselect Mouth, Jaw and Tongue. Capture a neutral head position before recording translation.
6. Choose **Record expression loop**, perform or play the scene, then **Stop expression recording**. Name it and choose **Save emotion / expression take**.
7. Choose **Stop tracking** to release display capture. Muting the camera contribution does not stop the input source.

Use **Desktop webcam** for physical cameras or a configured OBS Virtual Camera. The same subject selection, region masks, recording and playback apply. For its tracker monitor, select that subject in **Configure camera / Live Link** and set **Monitor Image > Trackers**. The new embedded monitor is for the display/local-file source.

## Local video scenes

Choose **Local video scene**, select an existing local file and enter **Scene in** and **Scene out** in seconds. In is inclusive, out is exclusive; out `0` means end of file. The reader uses the Windows-installed codecs, with MP4/H.264 recommended. It reads video only; it does not play or record audio or fetch URLs.

**Start tracking** auditions that scene once. **Record video scene from in point** restarts it and arms the recorder before playback, beginning the take at the first usable tracked frame. Playback stops at the out point or end of file. If the face disappears, the recorder stops and keeps the partial take; it does not join separate shots automatically. Missing initial tracking is omitted, and the saved take starts at zero. Long scenes can hit the existing five-minute/two-million-key recording limit.

Keys retain solved source-frame timestamps. The video runs in real time, so a slow solver can skip frames. This is not a frame-complete offline solve. A gap longer than the recorder's existing 250 ms threshold stops the take instead of stretching the motion. Stop and start again to replay; there is no seek/pause transport inside this source yet.

Restarting creates a fresh solver and resets neutral head calibration. For calibrated translation, audition with **Start tracking**, capture neutral, then use **Record expression loop** during the same playback. For **Record video scene from in point**, facial expression and head rotation work immediately; translation needs calibration during that run.

## Reuse a take

Saved takes appear in **Content/Odyssey/Animations**. Select one under **Loops** or **Play animation**, blend it with dialogue and other expression layers, or put its Animation Sequence on a compatible MetaHuman face in Sequencer over the desired scene. Keep RigLogic enabled. **Record animation** captures the combined result; **Record expression loop** captures selected source channels at their original strength. Camera blend controls the live mix, not the recorded source strengths.

## Implementation and limits

- `OdysseyVideoInput` enumerates Windows monitors, captures their desktop pixels with GDI, and decodes local video with Media Foundation on the sampler thread. Capture is explicitly started, video-only, and does not bypass protected/blank video surfaces. It does not download third-party media.
- Crop bounds are validated before sampling. Crops must be at least 64 pixels per side. Inputs are reduced, preserving aspect ratio, to at most 1280 pixels on the longest side; local video is limited to 8192 pixels per side. Facial solve quality still depends on a sufficiently large, sharp, visible face.
- `OdysseyVideoPerformance` uses Epic's public video-subject API, without changes to engine code. At most one frame is in flight to the solver. The preview uploads an owned BGRA copy and shows Epic's Trackers output, not an invented landmark overlay.
- Source edits are disabled during capture. Display removal/layout changes, decode errors, source removal, no-face results and stale tracking release the contribution. Stopping removes only the owned source. Closing the viewer releases it; switching character preserves the running source, like the existing webcam workflow.
- This captures facial expression and optional head motion. It does not infer psychological emotion labels, track multiple performers, recover occluded facial motion, or capture body animation. Hard cuts, profiles, compression, subtitles and small faces may interrupt tracking.

Automation tests **Odyssey.DNA.VideoPerformance.Policy** and **Odyssey.DNA.VideoPerformance.LocalVideo** check bounds, invalid inputs, no automatic capture, idempotent stop, synthetic AVI decoding, BGRA orientation/cropping, source timestamps, scene boundaries, cancellation and file-handle release. They do not require a physical camera, screen capture, or third-party footage. Run the existing camera/recording tests alongside them. Actual face-solving quality and display rendering require a visible performance and the normal GPU-enabled editor.

After building the plugin, run `./Unreal/TestVideoPerformance.ps1`. Use `-PluginDirectory` to point to another built editor-plugin directory. Reports are written to `Build/Diagnostics/VideoPerformance`.

References: [Epic real-time MetaHuman animation](https://dev.epicgames.com/documentation/metahuman/realtime-animation), [MetaHuman video source and tracker monitor](https://dev.epicgames.com/documentation/metahuman/using-a-metahuman-video-source-in-unreal-engine), [Microsoft Source Reader](https://learn.microsoft.com/en-us/windows/win32/medfound/source-reader).
