# Desktop webcam capture

In **Animation Suite > MetaHuman camera > Desktop webcam**:

1. Select **Logitech BRIO** (or another connected Windows webcam). Selection briefly opens only the camera to discover video tracks and formats, then releases it.
2. Use the preferred **1920 x 1080 / 30 fps** format, or choose another supported mode. The list includes the actual track and pixel format. If the workstation cannot keep up, try 1280 x 720 / 30 fps. Formats are discovered from the device; 4K is available only when exposed in a supported format by the connection and driver.
3. Choose **Start webcam**. OdysseyDNA creates its own MetaHuman Video Live Link subject, selects it, and enables camera performance. No microphone is opened and no take is saved automatically.
4. Face the camera and choose **Capture neutral head position** before using positional head motion. Keep your neutral pose while calibration counts down. Head rotation, translation and stabilization are enabled on the source; the existing region checkboxes control what reaches the character and recording.
5. Use **Camera blend**, facial/head masks, **Record expression loop**, or **Record animation** as with iPhone capture. The Animation Blueprint **Camera** source also receives this performance.
6. Choose **Stop webcam** to release the owned source. Turning off **Use camera performance** only mutes its contribution; it does not stop the device.

Listing devices does not open a camera. Selecting a device briefly opens video to discover formats. Closing OdysseyDNA stops its owned webcam source; changing character keeps the running source. Start/Stop never removes sources created separately in Live Link. The iPhone subject workflow remains available through **Configure camera / Live Link**. Camera loops contain selected solved curves and head tracks, not raw webcam video.

## BRIO and troubleshooting

- The BRIO can report an unusable track 0 while providing usable video on track 1. Discovery checks every video track, including after MediaOpenFailed, following Epic's UE 5.6 BRIO handling.
- Supported format filtering matches Epic's video picker: NV12, YUY2, UYVY or BGRA, dimensions above 500 pixels, and at least 24 fps. The default preference is 1080p/30, not the highest resolution or frame rate.
- No devices: check USB connection and Windows **Privacy & security > Camera > Let desktop apps access your camera**, then Refresh webcams.
- No formats or startup failure: close software that holds the camera, reselect it, and try another USB port. Source status includes Epic's processing state, resolution, FPS and dropped-frame report.
- Unplugging or losing tracking removes the live contribution through the existing freshness check. An active expression recording stops and keeps its partial take. Stop/reselect/start reconnects the device.
- Smooth live solving depends on the workstation, lighting and framing. Hardware discovery and processing are separate checks: a listed device does not guarantee that a face is being tracked.

## References

- [Epic: real-time MetaHuman animation](https://dev.epicgames.com/documentation/metahuman/realtime-animation) documents mono-camera/webcam capture through MetaHuman Live Link.
- [Logitech: BRIO 4K specifications](https://support.logi.com/hc/en-nz/articles/4415100718359-Specification-BRIO-4K-Webcam) documents USB 3.0 for 4K, with USB 2.0 limited to 1080p/30.

This integration targets the installed Unreal Engine 5.6 API. Webcam device management belongs to the editor plugin; packaged gameplay transport remains a separate integration.
