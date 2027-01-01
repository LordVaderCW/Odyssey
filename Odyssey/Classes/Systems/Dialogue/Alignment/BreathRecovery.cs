// Copyright (C) 2027 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;

namespace Odyssey.Classes.Systems.Dialogue.Alignment
{
    /// <summary>Locate isolated, noisy intakes before a voiced entrance in character audio.</summary>
    public static class BreathRecovery
    {
        // Inspect only the last 600 ms of a pause. A sharp early peak, a
        // decaying noisy tail and quiet margins distinguish this from a
        // sustained hiss, a click or the first syllable of the next word.
        private static bool Locate(PcmAudio audio,double end,out double start,out double stop)
        {
            start=stop=0;
            var levels=new double[60];
            int origin=(int)Math.Round((end-.6)*audio.SampleRate);
            if(origin<0)return false;
            int peak=0;
            for(int j=0;j<56;j++) {
                levels[j]=audio.Rms(origin+j*audio.SampleRate/100,origin+(j+1)*audio.SampleRate/100);
                if(levels[j]>levels[peak])peak=j;
            }
            if(levels[peak]<.010)return false;
            double floor=Math.Max(.002,levels[peak]*.075);
            int first=0,last=55;
            while(levels[first]<floor)++first;
            while(levels[last]<floor)--last;
            int length=last-first+1;
            if(first<7 || last>51 || length<13 || length>38 || peak-first>length*.5)return false;
            int noisy=0;
            for(int j=first;j<=last;j++) {
                if(levels[j]<floor)continue;
                int crossings=0;
                double previous=0;
                for(int f=origin+j*audio.SampleRate/100;f<origin+(j+1)*audio.SampleRate/100;f++) {
                    double value=0;
                    for(int c=0;c<audio.Channels;c++)value+=audio.Sample(f,c);
                    if(value*previous<0)crossings++;
                    previous=value;
                }
                if(crossings>=20 && crossings<=95)noisy++;
            }
            if(noisy<length*.65 || levels[last-1]>levels[peak]*.55)return false;
            start=end-.60+first*.01;
            stop=end-.60+(last+1)*.01;
            return true;
        }

        /// <summary>Split automatic silence only. Preserve the transcript and all word boundaries.</summary>
        public static int Recover(PcmAudio audio,PhonemeResource phones,CancellationToken cancellation)
        {
            if(phones.Estimated || !phones.Language.StartsWith("en",StringComparison.OrdinalIgnoreCase))return 0;
            int changes=0;
            for(int i=1;i+1<phones.Items.Count;i++) {
                cancellation.ThrowIfCancellationRequested();
                var gap=phones.Items[i];var next=phones.Items[i+1];
                if(gap.Symbol!="SIL" || gap.Manual || next.Manual || phones.Items[i-1].Manual ||
                    gap.End-gap.Start<.60 || gap.End>audio.Duration || next.Start-gap.End>.001 ||
                    !Animation.FacialAnimationGenerator.IsVowel(next.Symbol) || phones.Items[i-1].Symbol=="GASP")continue;
                double start,stop;
                if(!Locate(audio,gap.End,out start,out stop))continue;
                phones.Items.Insert(i+1,new TimedPhoneme{Symbol="GASP",Start=start,End=stop});
                phones.Items.Insert(i+2,new TimedPhoneme{Symbol="SIL",Start=stop,End=gap.End,Confidence=gap.Confidence});
                gap.End=start;
                i+=2;
                changes++;
            }
            return changes;
        }
    }
}
