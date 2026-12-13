// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "NativeMp3Decoder.h"
#include <windows.h>
#include <mfapi.h>
#include <mfidl.h>
#include <mfreadwrite.h>
#include <wrl/client.h>
#include <stdexcept>
#include <sstream>
#include <cstdint>

namespace
{
    using Microsoft::WRL::ComPtr;

    void Check(HRESULT result, const char* operation)
    {
        if (FAILED(result))
        {
            std::ostringstream message;
            message << operation << " failed (0x" << std::hex << static_cast<unsigned long>(result)
                << "). Check the MP3 file and Windows Media Foundation / Media Feature Pack installation.";
            throw std::runtime_error(message.str());
        }
    }

    class ComScope final
    {
    public:
        ComScope() : result_(CoInitializeEx(nullptr, COINIT_MULTITHREADED))
        {
            if (result_ != RPC_E_CHANGED_MODE) Check(result_, "COM initialization");
        }
        ~ComScope() { if (SUCCEEDED(result_)) CoUninitialize(); }
        ComScope(const ComScope&) = delete;
        ComScope& operator=(const ComScope&) = delete;
    private:
        HRESULT result_;
    };

    class MediaScope final
    {
    public:
        MediaScope() { Check(MFStartup(MF_VERSION, MFSTARTUP_FULL), "Media Foundation startup"); }
        ~MediaScope() { MFShutdown(); }
        MediaScope(const MediaScope&) = delete;
        MediaScope& operator=(const MediaScope&) = delete;
    };

    class BufferLock final
    {
    public:
        explicit BufferLock(IMFMediaBuffer* buffer) : buffer_(buffer), data(nullptr), length(0)
        { Check(buffer_->Lock(&data, nullptr, &length), "PCM buffer lock"); }
        ~BufferLock() { buffer_->Unlock(); }
        BufferLock(const BufferLock&) = delete;
        BufferLock& operator=(const BufferLock&) = delete;
        BYTE* data;
        DWORD length;
    private:
        IMFMediaBuffer* buffer_;
    };

    void ValidateFormat(IMFMediaType* type, unsigned int rate, unsigned int channels)
    {
        GUID subtype = {};
        Check(type->GetGUID(MF_MT_SUBTYPE, &subtype), "PCM subtype query");
        if (subtype != MFAudioFormat_PCM || MFGetAttributeUINT32(type, MF_MT_AUDIO_BITS_PER_SAMPLE, 0) != 16 ||
            MFGetAttributeUINT32(type, MF_MT_AUDIO_SAMPLES_PER_SECOND, 0) != rate ||
            MFGetAttributeUINT32(type, MF_MT_AUDIO_NUM_CHANNELS, 0) != channels ||
            MFGetAttributeUINT32(type, MF_MT_AUDIO_BLOCK_ALIGNMENT, 0) != channels * 2)
            throw std::runtime_error("Unsupported or changing decoded MP3 format; expected interleaved PCM16.");
    }
}

OdysseyLipSyncNative::DecodedAudio OdysseyLipSyncNative::DecodeMp3(const wchar_t* path)
{
    ComScope com;
    MediaScope media;
    ComPtr<IMFByteStream> file;
    Check(MFCreateFile(MF_ACCESSMODE_READ, MF_OPENMODE_FAIL_IF_NOT_EXIST, MF_FILEFLAGS_NONE, path, &file), "MP3 file open");
    ComPtr<IMFSourceReader> reader;
    Check(MFCreateSourceReaderFromByteStream(file.Get(), nullptr, &reader), "MP3 source reader creation");
    Check(reader->SetStreamSelection(static_cast<DWORD>(MF_SOURCE_READER_ALL_STREAMS), FALSE), "Stream deselection");
    Check(reader->SetStreamSelection(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), TRUE), "Audio stream selection");
    ComPtr<IMFMediaType> source;
    Check(reader->GetNativeMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), 0, &source), "MP3 source format query");
    GUID subtype = {};
    Check(source->GetGUID(MF_MT_SUBTYPE, &subtype), "MP3 subtype query");
    if (subtype != MFAudioFormat_MP3) throw std::runtime_error("The selected .mp3 file does not contain MPEG Layer III audio.");
    ComPtr<IMFMediaType> requested;
    Check(MFCreateMediaType(&requested), "PCM media type creation");
    Check(requested->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Audio), "Audio media type setup");
    Check(requested->SetGUID(MF_MT_SUBTYPE, MFAudioFormat_PCM), "PCM media type setup");
    Check(requested->SetUINT32(MF_MT_AUDIO_BITS_PER_SAMPLE, 16), "PCM bit depth setup");
    Check(reader->SetCurrentMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), nullptr, requested.Get()), "MP3 decoder negotiation");
    ComPtr<IMFMediaType> format;
    Check(reader->GetCurrentMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), &format), "Decoded format query");
    DecodedAudio result = {};
    result.sampleRate = MFGetAttributeUINT32(format.Get(), MF_MT_AUDIO_SAMPLES_PER_SECOND, 0);
    result.channels = MFGetAttributeUINT32(format.Get(), MF_MT_AUDIO_NUM_CHANNELS, 0);
    if (result.sampleRate < 8000 || result.sampleRate > 384000 || result.channels < 1 || result.channels > 2)
        throw std::runtime_error("Unsupported MP3 sample rate or channel count.");
    ValidateFormat(format.Get(), result.sampleRate, result.channels);
    unsigned int emptySamples = 0;
    for (;;)
    {
        DWORD flags = 0;
        ComPtr<IMFSample> sample;
        Check(reader->ReadSample(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), 0, nullptr, &flags, nullptr, &sample), "MP3 sample decoding");
        if ((flags & MF_SOURCE_READERF_ERROR) != 0) throw std::runtime_error("MP3 decoder reported a stream error.");
        if ((flags & MF_SOURCE_READERF_CURRENTMEDIATYPECHANGED) != 0)
        {
            format.Reset();
            Check(reader->GetCurrentMediaType(static_cast<DWORD>(MF_SOURCE_READER_FIRST_AUDIO_STREAM), &format), "Changed PCM format query");
            ValidateFormat(format.Get(), result.sampleRate, result.channels);
        }
        if (sample)
        {
            ComPtr<IMFMediaBuffer> buffer;
            Check(sample->ConvertToContiguousBuffer(&buffer), "PCM buffer conversion");
            BufferLock locked(buffer.Get());
            if (locked.length % (result.channels * 2) != 0) throw std::runtime_error("MP3 decoder produced an incomplete PCM frame.");
            const size_t count = locked.length / 2;
            if (count > 64000000 - result.samples.size()) throw std::runtime_error("Decoded audio exceeds 64 million samples.");
            const size_t offset = result.samples.size();
            result.samples.resize(offset + count);
            for (size_t i = 0; i < count; ++i)
            {
                const std::uint16_t bits = static_cast<std::uint16_t>(locked.data[i * 2] | (locked.data[i * 2 + 1] << 8));
                const int value = bits >= 32768 ? static_cast<int>(bits) - 65536 : bits;
                result.samples[offset + i] = static_cast<float>(value) / 32768.0f;
            }
            emptySamples = count == 0 ? emptySamples + 1 : 0;
        }
        else ++emptySamples;
        if ((flags & MF_SOURCE_READERF_ENDOFSTREAM) != 0) break;
        if (emptySamples > 1024) throw std::runtime_error("MP3 stream made no decoding progress.");
    }
    if (result.samples.empty()) throw std::runtime_error("MP3 contains no decodable audio samples.");
    return result;
}
