#pragma once
using namespace System;
using namespace System::IO;
using namespace Odyssey::Classes::Systems::Dialogue::Audio;

namespace OdysseyLipSync { namespace Interoperability {
    /// <summary>Windows MP3 implementation of the SDK decoder contract; owns all native resources.</summary>
    public ref class Mp3Decoder sealed : public IAudioDecoder
    {
    public:
        /// <summary>Decodes from the current stream position without closing the caller's stream.</summary>
        virtual PcmAudio^ Decode(Stream^ stream);
        /// <summary>Decodes a local MP3 to owned SDK PCM using Windows Media Foundation.</summary>
        static PcmAudio^ Load(String^ path);
    };

    /// <summary>Local audio import dispatch shared by host commands and interoperability tests.</summary>
    public ref class AudioImporter abstract sealed
    {
    public:
        /// <summary>Loads .wav through the SDK or .mp3 through the Windows native decoder.</summary>
        static PcmAudio^ Load(String^ path);
    };
}}
