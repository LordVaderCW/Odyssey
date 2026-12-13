// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Animation;
namespace Odyssey.Classes.Systems.Dialogue.Export
{
    /// <summary>Standard Unreal CurveTable CSV: one row per control, column headings are seconds.</summary>
    public static class UnrealCurveTableExporter
    {
        /// <summary>Samples curves at the declared frame rate, including the exact final time. Import with linear interpolation.</summary>
        public static string Write(FacialAnimation animation, CancellationToken cancellation)
        {
            if(animation == null) throw new ArgumentNullException("animation"); animation.Validate();
            int frames=(int)Math.Ceiling(animation.Duration*animation.FramesPerSecond);
            if(frames<1 || animation.Curves.Count==0 || (long)(frames+1)*animation.Curves.Count>2000000) throw new ArgumentException("Empty or oversized curve export.");
            var text=new StringBuilder("Name");
            for(int i=0;i<=frames;++i) text.Append(',').Append(Number(Math.Min(animation.Duration,(double)i/animation.FramesPerSecond)));
            text.AppendLine();
            foreach(var curve in animation.Curves)
            {
                cancellation.ThrowIfCancellationRequested();
                if(!System.Text.RegularExpressions.Regex.IsMatch(curve.Channel,"^[A-Za-z_][A-Za-z0-9_]*$")) throw new FormatException("Curve name cannot be imported as an Unreal control: "+curve.Channel);
                text.Append(curve.Channel);
                for(int i=0;i<=frames;++i) text.Append(',').Append(Number(curve.Evaluate(Math.Min(animation.Duration,(double)i/animation.FramesPerSecond))));
                text.AppendLine();
            }
            return text.ToString();
        }
        private static string Number(double value) { return value.ToString("R",CultureInfo.InvariantCulture); }
    }
}
