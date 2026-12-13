// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "AudioImporter.h"
#include "../Audio/NativeMp3Decoder.h"
#include <vcclr.h>
#include <stdexcept>

namespace OdysseyLipSync { namespace Interoperability {
    PcmAudio^ Mp3Decoder::Load(String^ path)
    {
        if (String::IsNullOrWhiteSpace(path)) throw gcnew ArgumentException("An MP3 path is required.", "path");
        String^ fullPath = Path::GetFullPath(path);
        auto info = gcnew FileInfo(fullPath);
        if (!info->Exists) throw gcnew FileNotFoundException("MP3 recording not found.", fullPath);
        if (info->Length > 256000000) throw gcnew FormatException("MP3 source exceeds 256 MB.");
        pin_ptr<const wchar_t> nativePath = PtrToStringChars(fullPath);
        try
        {
            auto decoded = OdysseyLipSyncNative::DecodeMp3(nativePath);
            auto samples = gcnew array<float>(static_cast<int>(decoded.samples.size()));
            if (samples->Length > 0)
            {
                pin_ptr<float> destination = &samples[0];
                memcpy(destination, decoded.samples.data(), decoded.samples.size() * sizeof(float));
            }
            return gcnew PcmAudio(decoded.sampleRate, decoded.channels, samples);
        }
        catch (const std::exception& error) { throw gcnew FormatException(gcnew String(error.what())); }
    }

    PcmAudio^ Mp3Decoder::Decode(Stream^ stream)
    {
        if (stream == nullptr || !stream->CanRead) throw gcnew ArgumentException("A readable MP3 stream is required.", "stream");
        String^ temporary = Path::Combine(Path::GetTempPath(), "OdysseyMp3-" + Guid::NewGuid().ToString("N") + ".mp3");
        bool created = false;
        try
        {
            auto file = gcnew FileStream(temporary, FileMode::CreateNew, FileAccess::Write, FileShare::None);
            created = true;
            try
            {
                auto buffer = gcnew array<Byte>(65536);
                int count; Int64 total = 0;
                while ((count = stream->Read(buffer, 0, buffer->Length)) > 0)
                {
                    total += count;
                    if (total > 256000000) throw gcnew FormatException("MP3 source exceeds 256 MB.");
                    file->Write(buffer, 0, count);
                }
            }
            finally { delete file; }
            return Load(temporary);
        }
        finally { if (created) File::Delete(temporary); }
    }

    PcmAudio^ AudioImporter::Load(String^ path)
    {
        String^ extension = Path::GetExtension(path);
        if (String::Equals(extension, ".wav", StringComparison::OrdinalIgnoreCase))
        {
            if((gcnew FileInfo(path))->Length>256000000) throw gcnew FormatException("Audio source exceeds 256 MB.");
            auto bytes=File::ReadAllBytes(path);
            auto info=Odyssey::Classes::Systems::SoundSystem::Resources::clsSoundFormatInspector::InspectSound(bytes); info->Validate();
            auto payload=gcnew MemoryStream(bytes,info->DataOffset,info->DataSize,false);
            try { if(info->IsMPEG) { auto decoder=gcnew Mp3Decoder(); return decoder->Decode(payload); } return (gcnew WaveDecoder())->Decode(payload); }
            finally { delete payload; }
        }
        if (String::Equals(extension, ".mp3", StringComparison::OrdinalIgnoreCase)) return Mp3Decoder::Load(path);
        throw gcnew NotSupportedException("Supported audio imports are WAV and MP3.");
    }
}}
