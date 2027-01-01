// Copyright (C) 2027 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Alignment
{
    /// <summary>Recovers a sustained lateral cut short by a word boundary.</summary>
    public static class VoicedRelease
    {
        /// <summary>Move only the character's automatic L/SIL boundary. Keep the provider alignment intact.</summary>
        public static int ExtendFinalL(PcmAudio audio, PhonemeResource phones, CancellationToken cancellation)
        {
            int changes=0, window=audio.SampleRate/50;
            if(phones.Estimated || window<2)return 0;
            for(int i=1;i+1<phones.Items.Count;i++) {
                cancellation.ThrowIfCancellationRequested();
                var vowel=phones.Items[i-1];var lateral=phones.Items[i];var gap=phones.Items[i+1];
                if(lateral.Symbol!="L" || gap.Symbol!="SIL" || lateral.Manual || gap.Manual || vowel.Manual ||
                    vowel.Symbol.TrimEnd('0','1','2')!="AY" || vowel.Word!=lateral.Word ||
                    Math.Abs(vowel.End-lateral.Start)>.001 || Math.Abs(gap.Start-lateral.End)>.001 ||
                    lateral.End-lateral.Start>.10 || gap.End-gap.Start<.28 || gap.End>audio.Duration)continue;

                int start=(int)Math.Round(lateral.End*audio.SampleRate);
                if(start<window)continue;
                double reference=audio.Rms(start-window,start);
                if(reference<.005)continue;
                // Require continuous low-frequency energy followed by a clear
                // decay. Do not follow a new onset, hiss or steady room noise.
                double floor=Math.Max(.0015,reference*.10);
                int limit=Math.Min(20,(int)((gap.End-gap.Start-.10)*audio.SampleRate/window));
                int last=0,quiet=0;
                for(int j=0;j<limit && quiet<2;j++) {
                    int first=start+j*window;
                    double level=audio.Rms(first,first+window);
                    if(level<floor){if(j==0)break;quiet++;continue;}
                    if(level>reference*2.2 || (j==0 && level<reference*.35))break;
                    int crossings=0;
                    // Ignore fluctuations near zero in the decaying tail.
                    for(int ch=0;ch<audio.Channels;ch++) {
                        int sign=0;
                        for(int f=first;f<first+window;f++) {
                            double sample=audio.Sample(f,ch);
                            if(Math.Abs(sample)<level*.20)continue;
                            int next=Math.Sign(sample);
                            if(sign!=0 && next!=sign)crossings++;
                            sign=next;
                        }
                    }
                    if(crossings<2 || crossings>80*audio.Channels)break;
                    last=j+1;quiet=0;
                }
                if(last<5 || quiet<2)continue;
                gap.Start=lateral.End=lateral.End+last*(double)window/audio.SampleRate;
                changes++;
            }
            return changes;
        }
    }
}
