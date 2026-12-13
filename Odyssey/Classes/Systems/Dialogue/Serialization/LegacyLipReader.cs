// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.Dialogue.Animation;
namespace Odyssey.Classes.Systems.Dialogue.Serialization
{
    /// <summary>Reads KotOR LIP V1.0 timed mouth poses. These are visemes, not recognized phonemes.</summary>
    public static class LegacyLipReader
    {
        // Neutral, EE, EH, AH, OH, OOH, Y, STS, FV, NG, TH, MPB, TD, SH, L, KG.
        // Artistic retargeting defaults for jaw, closure, round, stretch, tongue and bite.
        private static readonly double[,] Poses = {
            {0,0,0,0,0,0},{.25,0,0,.85,0,0},{.5,0,0,.4,0,0},{.85,0,0,.1,0,0},
            {.45,0,.8,0,0,0},{.2,0,1,0,0,0},{.25,0,0,.6,0,0},{.1,0,0,.35,0,0},
            {.15,0,0,.15,0,1},{.25,0,0,.1,.4,0},{.25,0,0,.1,1,0},{0,1,0,0,0,0},
            {.25,0,0,.15,.8,0},{.2,0,.4,0,0,0},{.3,0,0,.15,.9,0},{.3,0,0,.1,.3,0}
        };
        /// <summary>Loads and validates a bounded binary LIP; source timestamps are retained exactly as double seconds.</summary>
        public static FacialAnimation Load(string path)
        {
            using (var stream = File.OpenRead(path))
            {
                if (stream.Length < 16 || stream.Length > 10000016) throw new FormatException("Invalid LIP file size.");
                using (var reader = new BinaryReader(stream))
                {
                    if (Encoding.ASCII.GetString(reader.ReadBytes(8)) != "LIP V1.0") throw new FormatException("Expected KotOR LIP V1.0.");
                    double duration = reader.ReadSingle(); uint count = reader.ReadUInt32();
                    if (Double.IsNaN(duration) || Double.IsInfinity(duration) || duration <= 0 || duration > 86400 || count > 300000 || stream.Length != 16L + 5L * count)
                        throw new FormatException("Invalid LIP duration or frame count.");
                    var result = new FacialAnimation { Duration = duration };
                    foreach (string channel in new[] {"jawOpen","lipClose","lipRound","lipStretch","tongueUp","lowerLipBite"})
                        result.Curves.Add(new FacialCurve { Channel = channel, Manual = true });
                    double previous = -1;
                    for (uint i=0; i<count; ++i)
                    {
                        double time = reader.ReadSingle(); int shape = reader.ReadByte();
                        if (Double.IsNaN(time) || Double.IsInfinity(time) || time < 0 || time > duration || time < previous || shape > 15)
                            throw new FormatException("Invalid LIP timestamp or mouth shape.");
                        for (int c=0; c<6; ++c)
                        {
                            var keys = result.Curves[c].Keys;
                            // Last key wins at identical timestamps, matching the original pose timeline.
                            if (time == previous) keys.RemoveAt(keys.Count-1);
                            keys.Add(new FacialKey { Time=time, Value=Poses[shape,c], Interpolation=FacialInterpolation.Linear });
                        }
                        previous=time;
                    }
                    result.Validate(); return result;
                }
            }
        }
    }
}
