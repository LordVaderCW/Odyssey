// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Odyssey.Classes.Systems.Dialogue.Audio
{
    /// <summary>Extensible decoder boundary for WAV and externally supplied MP3/FLAC/OGG decoders.</summary>
    public interface IAudioDecoder
    {
        /// <summary>Decodes a readable seekable stream without taking ownership.</summary>
        PcmAudio Decode(Stream stream);
    }
    /// <summary>Immutable interleaved normalized PCM. Frame times use double-precision seconds.</summary>
    public sealed class PcmAudio
    {
        private readonly float[] samples;
        /// <summary>Copies finite samples in [-1,1] into an independently owned clip.</summary>
        public PcmAudio(int sampleRate, int channels, float[] interleaved)
        {
            if (sampleRate < 8000 || sampleRate > 384000 || channels < 1 || channels > 8 || interleaved == null || interleaved.Length % channels != 0)
                throw new ArgumentException("Invalid PCM dimensions.");
            foreach (float value in interleaved) if (Single.IsNaN(value) || Single.IsInfinity(value) || value < -1 || value > 1) throw new ArgumentException("Invalid PCM sample.");
            SampleRate = sampleRate; Channels = channels; samples = (float[])interleaved.Clone();
        }
        /// <summary>Frames per second.</summary>
        public int SampleRate { get; private set; }
        /// <summary>Interleaved channel count.</summary>
        public int Channels { get; private set; }
        /// <summary>Number of multichannel sample frames.</summary>
        public int FrameCount { get { return samples.Length / Channels; } }
        /// <summary>Clip duration in seconds.</summary>
        public double Duration { get { return (double)FrameCount / SampleRate; } }
        /// <summary>Returns a single normalized channel sample.</summary>
        public float Sample(int frame, int channel)
        {
            if (frame < 0 || frame >= FrameCount || channel < 0 || channel >= Channels) throw new ArgumentOutOfRangeException("frame");
            return samples[frame * Channels + channel];
        }
        /// <summary>Returns the greatest absolute sample in the half-open frame interval.</summary>
        public double Peak(int start, int end) { Check(start, end); double peak = 0; for (int i = start * Channels; i < end * Channels; ++i) peak = Math.Max(peak, Math.Abs(samples[i])); return peak; }
        /// <summary>Returns RMS across channels in the half-open frame interval.</summary>
        public double Rms(int start, int end)
        {
            Check(start, end); double sum = 0; for (int i = start * Channels; i < end * Channels; ++i) sum += (double)samples[i] * samples[i];
            return end == start ? 0 : Math.Sqrt(sum / ((end - start) * Channels));
        }
        /// <summary>Returns absolute-peak waveform buckets, preserving spikes in any channel.</summary>
        public float[] Waveform(int buckets)
        {
            if (buckets < 1 || buckets > 1000000) throw new ArgumentOutOfRangeException("buckets"); var result = new float[buckets];
            for (int i = 0; i < buckets; ++i) result[i] = (float)Peak((int)((long)i * FrameCount / buckets), (int)((long)(i + 1) * FrameCount / buckets));
            return result;
        }
        /// <summary>Returns an independently owned, frame-aligned slice.</summary>
        public PcmAudio Trim(double start, double end)
        {
            if (Double.IsNaN(start) || Double.IsNaN(end) || start < 0 || end < start || end > Duration) throw new ArgumentOutOfRangeException("start");
            int first = (int)Math.Round(start * SampleRate), last = (int)Math.Round(end * SampleRate);
            var copy = new float[(last - first) * Channels]; Array.Copy(samples, first * Channels, copy, 0, copy.Length); return new PcmAudio(SampleRate, Channels, copy);
        }
        /// <summary>Peak-normalizes a copy; silent clips stay silent.</summary>
        public PcmAudio Normalize(double target)
        {
            if (Double.IsNaN(target) || target <= 0 || target > 1) throw new ArgumentOutOfRangeException("target");
            double peak = Peak(0, FrameCount), gain = peak == 0 ? 1 : target / peak; var copy = new float[samples.Length];
            for (int i = 0; i < copy.Length; ++i) copy[i] = (float)(samples[i] * gain); return new PcmAudio(SampleRate, Channels, copy);
        }
        /// <summary>Converts sample rate using a windowed-sinc low-pass filter with 32 source taps on each side.</summary>
        public PcmAudio Resample(int rate)
        {
            if (rate < 8000 || rate > 384000) throw new ArgumentOutOfRangeException("rate");
            if (rate == SampleRate) return new PcmAudio(rate, Channels, samples);
            long length = (long)Math.Round((double)FrameCount * rate / SampleRate) * Channels;
            if (length > 64000000) throw new ArgumentException("Resampled clip exceeds the memory limit.");
            var output = new float[(int)length]; double cutoff = Math.Min(1.0, (double)rate / SampleRate) * 0.95;
            for (int frame = 0; frame < output.Length / Channels; ++frame)
            {
                double position = (double)frame * SampleRate / rate; int center = (int)position;
                for (int channel = 0; channel < Channels; ++channel)
                {
                    double total = 0, weight = 0;
                    for (int tap = center - 32; tap <= center + 32; ++tap)
                    {
                        if (tap < 0 || tap >= FrameCount) continue;
                        double delta = position - tap, x = Math.PI * delta * cutoff;
                        double w = (Math.Abs(x) < 1e-12 ? cutoff : Math.Sin(x) / (Math.PI * delta)) * (0.5 + 0.5 * Math.Cos(Math.PI * delta / 33));
                        total += samples[tap * Channels + channel] * w; weight += w;
                    }
                    output[frame * Channels + channel] = (float)Math.Max(-1, Math.Min(1, Math.Abs(weight) < 1e-12 ? 0 : total / weight));
                }
            }
            return new PcmAudio(rate, Channels, output);
        }
        /// <summary>Finds RMS silence windows as start/end second pairs, including a trailing interval.</summary>
        public List<double[]> DetectSilence(double threshold, double minimumSeconds)
        {
            if (Double.IsNaN(threshold) || threshold < 0 || threshold > 1 || Double.IsNaN(minimumSeconds) || minimumSeconds <= 0 || Double.IsInfinity(minimumSeconds)) throw new ArgumentOutOfRangeException("threshold");
            var result = new List<double[]>(); int window = Math.Max(1, SampleRate / 100), begin = -1;
            for (int start = 0; start < FrameCount; start += window)
            {
                bool silent = Rms(start, Math.Min(FrameCount, start + window)) <= threshold;
                if (silent && begin < 0) begin = start;
                if (!silent && begin >= 0) { if ((double)(start - begin) / SampleRate >= minimumSeconds) result.Add(new[] { (double)begin / SampleRate, (double)start / SampleRate }); begin = -1; }
            }
            if (begin >= 0 && (double)(FrameCount - begin) / SampleRate >= minimumSeconds) result.Add(new[] { (double)begin / SampleRate, Duration });
            return result;
        }
        /// <summary>Encodes standard 16-bit little-endian PCM WAV for playback and interchange.</summary>
        public byte[] ToWave()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream); writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + samples.Length * 2);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)Channels);
                writer.Write(SampleRate); writer.Write(SampleRate * Channels * 2); writer.Write((short)(Channels * 2)); writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(samples.Length * 2);
                foreach (float sample in samples) writer.Write((short)Math.Round(sample < 0 ? sample * 32768 : sample * 32767));
                writer.Flush(); return stream.ToArray();
            }
        }
        private void Check(int start, int end) { if (start < 0 || end < start || end > FrameCount) throw new ArgumentOutOfRangeException("start"); }
    }

    /// <summary>Dependency-free RIFF/WAVE decoder for PCM 8/16/24/32-bit and IEEE float32.</summary>
    public sealed class WaveDecoder : IAudioDecoder
    {
        /// <summary>Loads a WAV file with a bounded memory budget.</summary>
        public static PcmAudio Load(string path) { using (var stream = File.OpenRead(path)) return new WaveDecoder().Decode(stream); }
        /// <summary>Decodes from the stream's current position; leaves the stream open.</summary>
        public PcmAudio Decode(Stream stream)
        {
            if (stream == null || !stream.CanRead || !stream.CanSeek) throw new ArgumentException("A readable seekable stream is required.");
            var reader = new BinaryReader(stream); long begin = stream.Position;
            if (stream.Length - begin < 12 || FourCC(reader) != "RIFF") throw new FormatException("Expected RIFF WAV.");
            long end = begin + 8 + reader.ReadUInt32();
            if (end > stream.Length || end < begin + 12 || FourCC(reader) != "WAVE") throw new FormatException("Invalid WAV envelope.");
            int format = 0, channels = 0, rate = 0, bits = 0, alignment = 0; long data = -1, size = 0; bool hasFormat = false;
            while (stream.Position + 8 <= end)
            {
                string chunk = FourCC(reader); uint count = reader.ReadUInt32(); long next = stream.Position + count;
                if (next > end) throw new FormatException("Truncated WAV chunk.");
                if (chunk == "fmt ")
                {
                    if (hasFormat || count < 16) throw new FormatException("Invalid/duplicate WAV format."); hasFormat = true;
                    format = reader.ReadUInt16(); channels = reader.ReadUInt16(); rate = reader.ReadInt32(); int byteRate = reader.ReadInt32(); alignment = reader.ReadUInt16(); bits = reader.ReadUInt16();
                    if (channels < 1 || channels > 8 || rate < 8000 || rate > 384000 || alignment != channels * (bits / 8) || byteRate != rate * alignment) throw new FormatException("Inconsistent WAV format fields.");
                }
                else if (chunk == "data") { if (data >= 0) throw new FormatException("Multiple WAV data chunks are not supported."); data = stream.Position; size = count; }
                stream.Position = next + (count & 1);
                if (stream.Position > end) throw new FormatException("Missing WAV padding.");
            }
            if (stream.Position != end || !hasFormat || data < 0) throw new FormatException("Incomplete WAV.");
            if (!((format == 1 && (bits == 8 || bits == 16 || bits == 24 || bits == 32)) || (format == 3 && bits == 32))) throw new NotSupportedException("WAV encoding is not PCM8/16/24/32 or IEEE float32.");
            if (size % alignment != 0 || size / (bits / 8) > 64000000) throw new FormatException("Invalid or oversized WAV data.");
            var samples = new float[(int)(size / (bits / 8))]; stream.Position = data;
            for (int i = 0; i < samples.Length; ++i)
            {
                if (format == 3) samples[i] = reader.ReadSingle();
                else if (bits == 8) samples[i] = (reader.ReadByte() - 128) / 128f;
                else if (bits == 16) samples[i] = reader.ReadInt16() / 32768f;
                else if (bits == 32) samples[i] = (float)(reader.ReadInt32() / 2147483648.0);
                else { int value = reader.ReadByte() | (reader.ReadByte() << 8) | (reader.ReadByte() << 16); if ((value & 0x800000) != 0) value |= unchecked((int)0xff000000); samples[i] = value / 8388608f; }
            }
            return new PcmAudio(rate, channels, samples);
        }
        private static string FourCC(BinaryReader reader) { return Encoding.ASCII.GetString(reader.ReadBytes(4)); }
    }
}
