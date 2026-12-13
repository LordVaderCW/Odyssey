#pragma once
#include <vector>

namespace OdysseyLipSyncNative
{
    /// <summary>Owned interleaved PCM returned across the native/managed import boundary.</summary>
    struct DecodedAudio
    {
        unsigned int sampleRate;
        unsigned int channels;
        std::vector<float> samples;
    };

    /// <summary>Decodes a local MP3 with Windows Media Foundation. Throws std::runtime_error on failure.</summary>
    DecodedAudio DecodeMp3(const wchar_t* path);
}
