// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;
using Odyssey.Classes.Systems.Dialogue.Providers;
using Odyssey.Classes.Systems.Dialogue.Script;

namespace Odyssey.Classes.Systems.Dialogue.Alignment
{
    /// <summary>Checks acoustic pauses for a missed breath followed by a short nasal sound.</summary>
    public static class HmphRecovery
    {
        // Only inspect interior pauses. Leave a margin for unvoiced word tails and
        // require quiet on both sides of one sustained event, not a click or hiss.
        private static bool TryLocate(PcmAudio audio, TimedPhoneme gap, out double start, out double turn, out double end)
        {
            start=turn=end=0;
            double span=gap.End-gap.Start;
            if(gap.Manual || gap.Symbol!="SIL" || span<.34 || span>2.5 || gap.End>audio.Duration)return false;
            int count=(int)Math.Floor(span*100);
            var level=new double[count];
            double peak=0;
            int origin=(int)Math.Round(gap.Start*audio.SampleRate);
            for(int i=4;i<count-4;i++) {
                level[i]=audio.Rms(origin+i*audio.SampleRate/100,origin+(i+1)*audio.SampleRate/100);
                peak=Math.Max(peak,level[i]);
            }
            if(peak<.006)return false;
            // A lower-energy, noisy lead-in changes to a louder, lower-frequency
            // pulse. Count sign changes over 10 ms, independent of sample rate.
            int first=4,last=count-5;
            while(level[first]<peak*.06)first++;
            while(level[last]<peak*.06)last--;
            if(first<8 || last>count-9 || last-first<11 || last-first>40)return false;
            int split=first;
            while(split<=last && level[split]<peak*.40)split++;
            if(split-first<6 || split-first>25 || last-split<3 || last-split>16)return false;
            int breath=0,voice=0;
            for(int i=first;i<=last;i++) {
                int changes=0;
                double previous=0;
                for(int frame=origin+i*audio.SampleRate/100;frame<origin+(i+1)*audio.SampleRate/100;frame++) {
                    double sample=0;
                    for(int ch=0;ch<audio.Channels;ch++)sample+=audio.Sample(frame,ch);
                    if(sample*previous<0)changes++;
                    previous=sample;
                }
                if(i<split && level[i]>=peak*.05 && changes>=36)breath++;
                if(i>=split && level[i]>=peak*.35 && changes>=1 && changes<=32)voice++;
            }
            if(breath<.60*(split-first) || voice<3)return false;
            start=gap.Start+first*.01;turn=gap.Start+split*.01;end=gap.Start+(last+1)*.01;
            return true;
        }

        // Scope the cue to the matched script lines either side of this exact gap.
        // A cue elsewhere in the screenplay must not authorize every breath.
        private static bool Scripted(IList<DialogueLine> script, DialogueAudioMatchReport report,
            RecognizedWord before, RecognizedWord after)
        {
            var left=report.Matches.Find(m=>m.Start<=(before.Start+before.End)*.5 && m.End>=(before.Start+before.End)*.5);
            var right=report.Matches.Find(m=>m.Start<=(after.Start+after.End)*.5 && m.End>=(after.Start+after.End)*.5);
            if(left==null || right==null)return false;
            int i=0;
            while(i<script.Count && script[i].Id!=left.DialogueId)i++;
            string text="";
            for(int j=i;j<script.Count && j<=i+2;j++) {
                var line=script[j];
                if(!String.Equals(line.Character,report.SelectedCharacter,StringComparison.OrdinalIgnoreCase))return false;
                text+=" "+line.Text;
                if(line.Id==right.DialogueId) {
                    var tokens=Regex.Matches(text,@"[\p{L}\p{N}]+");
                    for(int t=1;t+1<tokens.Count;t++)
                        if(String.Equals(tokens[t].Value,"hmph",StringComparison.OrdinalIgnoreCase)
                            && String.Equals(tokens[t-1].Value,before.Text.TrimEnd('.',',','!','?',':',';'),StringComparison.OrdinalIgnoreCase)
                            && String.Equals(tokens[t+1].Value,after.Text.TrimEnd('.',',','!','?',':',';'),StringComparison.OrdinalIgnoreCase))return true;
                    return false;
                }
            }
            return false;
        }

        /// <summary>Fills a confirmed HH-M cue in an existing alignment and transcript.
        /// Other candidate sounds are reported for review. Surrounding timings stay intact.</summary>
        public static int Recover(PcmAudio audio, ForcedAlignmentResult alignment, DialogueAudioMatchReport report,
            IList<DialogueLine> script, CancellationToken cancellation, Action<string> log)
        {
            if(!String.Equals(alignment.Words.Language,"en",StringComparison.OrdinalIgnoreCase))return 0;
            var phones=alignment.Phonemes.Items;
            var words=alignment.Words.Words;
            var transcript=report.Recognition.Words;
            int recovered=0,wi=0,ri=0;
            for(int i=1;i+1<phones.Count;i++) {
                cancellation.ThrowIfCancellationRequested();
                var gap=phones[i];
                double start,turn,end;
                if(!TryLocate(audio,gap,out start,out turn,out end))continue;
                while(wi<words.Count && words[wi].End<=start)wi++;
                while(ri<transcript.Count && transcript[ri].End<=start)ri++;
                if(wi==0 || ri==0 || wi==words.Count || ri==transcript.Count ||
                    words[wi].Start<end || transcript[ri].Start<end)continue;
                if(!Scripted(script,report,transcript[ri-1],transcript[ri])) {
                    if(log!=null)log(String.Format("Review possible Hmph at {0:F2} s. No matching scripted cue. Kept the pause.",start));
                    continue;
                }
                if(words.Count>=100000 || transcript.Count>=100000 || phones.Count>999997)break;
                words.Insert(wi++,new RecognizedWord{Text="hmph",Start=start,End=end});
                transcript.Insert(ri++,new RecognizedWord{Text="Hmph!",Start=start,End=end});
                double finish=gap.End;
                gap.End=start;
                phones.InsertRange(i+1,new[]{
                    new TimedPhoneme{Word="hmph",Symbol="HH",Start=start,End=turn},
                    new TimedPhoneme{Word="hmph",Symbol="M",Start=turn,End=end},
                    new TimedPhoneme{Symbol="SIL",Start=end,End=finish}
                });
                i+=3;recovered++;
                if(log!=null)log(String.Format("Recovered scripted Hmph at {0:F2}-{1:F2} s. Review the HH-M timing.",start,end));
            }
            if(recovered>0) {
                if(alignment.ReviewWords.Count<100000 && !alignment.ReviewWords.Contains("hmph"))alignment.ReviewWords.Add("hmph");
                alignment.Validate();report.Recognition.Validate();
            }
            return recovered;
        }
    }
}

