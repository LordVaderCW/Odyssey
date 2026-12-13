# Audio decoder fixtures

These are newly generated sine waves, with no recorded speech or third-party media.
FFmpeg is used only to regenerate tests, never required by the application decoder.

```powershell
ffmpeg -f lavfi -i 'sine=frequency=440:sample_rate=44100:duration=0.6' -c:a libmp3lame -b:a 96k -map_metadata -1 mono-cbr.mp3
ffmpeg -f lavfi -i 'aevalsrc=0.2*sin(2*PI*440*t)|0.1*sin(2*PI*880*t):s=48000:d=0.6' -c:a libmp3lame -q:a 3 -map_metadata -1 stereo-vbr.mp3
```

The test accepts codec delay/padding in MP3 duration and verifies decoded amplitude,
sample rates, channel separation, stream ownership and malformed-file rejection.
