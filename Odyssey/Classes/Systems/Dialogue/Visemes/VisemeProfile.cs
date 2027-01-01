// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Dialogue.Visemes
{
    /// <summary>Editable phoneme-to-viseme profile with normalized abstract facial poses.</summary>
    public sealed class VisemeProfile
    {
        /// <summary>Creates an empty version-one profile.</summary>
        public VisemeProfile() { Format = "ovis"; Version = 1; Name = "Custom"; Phonemes = new Dictionary<string,string>(); Poses = new Dictionary<string,Dictionary<string,double>>(); }
        /// <summary>Resource discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Schema version.</summary>
        public int Version { get; set; }
        /// <summary>Profile display name.</summary>
        public string Name { get; set; }
        /// <summary>ARPABET base symbol to viseme name.</summary>
        public Dictionary<string,string> Phonemes { get; set; }
        /// <summary>Viseme poses as abstract channel weights.</summary>
        public Dictionary<string,Dictionary<string,double>> Poses { get; set; }
        /// <summary>Resolves a phoneme; unknown symbols return the neutral pose.</summary>
        public string Resolve(string phoneme)
        {
            if (String.IsNullOrEmpty(phoneme)) return "Neutral";
            string value;
            if (Phonemes.TryGetValue(phoneme, out value)) return value;
            // An explicitly authored stress variant takes precedence over its base vowel.
            string symbol = phoneme.ToUpperInvariant();
            if (Animation.FacialAnimationGenerator.IsVowel(symbol)) symbol = symbol.TrimEnd('0','1','2');
            return Phonemes.TryGetValue(symbol, out value) ? value : "Neutral";
        }
        /// <summary>Returns a normalized pose channel, defaulting to neutral.</summary>
        public double Weight(string phoneme, string channel)
        { Dictionary<string,double> pose; double value; return Poses.TryGetValue(Resolve(phoneme), out pose) && pose.TryGetValue(channel, out value) ? value : 0; }
        /// <summary>Validates mapping targets and normalized finite channel weights.</summary>
        public void Validate()
        {
            if (Format != "ovis" || Version != 1 || String.IsNullOrEmpty(Name) || Phonemes == null || Poses == null || !Poses.ContainsKey("Neutral") || Phonemes.Count > 4096 || Poses.Count > 256) throw new FormatException("Invalid viseme profile.");
            foreach (var item in Phonemes) if (String.IsNullOrEmpty(item.Key) || item.Value == null || !Poses.ContainsKey(item.Value)) throw new FormatException("Invalid phoneme mapping.");
            foreach (var pose in Poses)
            {
                if (String.IsNullOrEmpty(pose.Key) || pose.Value == null || pose.Value.Count > 256) throw new FormatException("Invalid viseme pose.");
                foreach (var weight in pose.Value) if (String.IsNullOrEmpty(weight.Key) || Double.IsNaN(weight.Value) || weight.Value < 0 || weight.Value > 1) throw new FormatException("Invalid viseme weight.");
            }
        }
        /// <summary>Returns an independent basic English ARPABET profile with independent lip surfaces and corners.</summary>
        public static VisemeProfile CreateEnglish()
        {
            var result = new VisemeProfile { Name = "English basic articulation" };
            Add(result,"Neutral","SIL UNK",0,0,0,0,0,0);
            Add(result,"Closed","P B M",0,1,0,0,0,0);
            Add(result,"Bite","F V",0.10,0,0,0.15,0,1);
            Add(result,"Round","UW UX",.24,0,.78,0,.14,0);
            Add(result,"Wide","IY Y",.22,0,0,.58,.18,0);
            Add(result,"Open","AA AY AW",.80,0,.06,.10,0,0);
            Add(result,"Tongue","T D N",.245,0,0,.10,.125,0);
            Add(result,"Consonant","G HH K NG",.23,0,0,.08,.08,0);
            // The seal provides contact. Only a light press and upper lip
            // descent are needed once the rims meet.
            Detail(result,"Closed",0,0,.22,.28,.25,0,0,0);
            Detail(result,"Bite",.15,0,0,.17,.1,0,0,0);
            Detail(result,"Round",.05,.08,0,0,0,.55,0,0);
            Detail(result,"Wide",.15,.12,0,0,0,0,.25,0);
            Detail(result,"Open",.2,.3,0,0,0,.05,.05,0);
            Detail(result,"Tongue",.1,.08,0,0,0,0,.05,0);
            Detail(result,"Consonant",.08,.07,0,0,0,0,.08,0);
            // Upper lip lowering is independent of rolling/thinning the lip surface.
            result.Poses["Closed"]["upperLipDown"] = .06;
            result.Poses["Round"]["upperLipDown"] = .3;
            result.Poses["Consonant"]["upperLipDown"] = .12;
            result.Poses["Open"]["tongueDown"] = .30;
            result.Poses["Tongue"]["tongueTipUp"] = .65;
            // jaw, rounding, stretch, tongue body, tip, lowering and dental advance.
            Variant(result,"FrontOpen","AE","Open",.68,0,.37,0,0,.21,0);
            Variant(result,"MidFront","EH EY","Wide",.46,0,.34,.05,0,0,0);
            Variant(result,"ShortI","IH IX","Wide",.28,0,.26,.12,0,0,0);
            Variant(result,"Central","AH","Consonant",.43,0,.06,0,0,.10,0);
            Variant(result,"Reduced","AX","Consonant",.25,0,.04,0,0,.04,0);
            Variant(result,"BackOpen","AO OY","Open",.57,.36,0,0,0,.12,0);
            Variant(result,"MidRound","OW","Round",.47,.48,0,.04,0,0,0);
            Variant(result,"ShortU","UH","Round",.32,.36,0,.08,0,0,0);
            Variant(result,"Glide","W","Round",.14,.85,0,.10,0,0,0);
            Variant(result,"Rhotic","R ER AXR","Consonant",.26,.25,.02,.20,.13,0,0);
            Variant(result,"Lateral","L","Tongue",.31,0,.09,.16,.86,0,0);
            result.Poses["Lateral"]["tongueNarrow"]=.45;
            result.Poses["Lateral"]["tongueThin"]=.38;
            Variant(result,"Dental","TH DH","Tongue",.33,0,.12,.16,.16,0,.20);
            result.Poses["Dental"]["tongueNarrow"]=.38;
            result.Poses["Dental"]["tongueThin"]=1;
            result.Poses["Dental"]["upperLipRaise"]=.14;
            result.Poses["Dental"]["lowerLipDepress"]=0;
            result.Poses["Dental"]["lowerLipUp"]=.17;
            result.Poses["Dental"]["cornerNarrow"]=.12;
            Variant(result,"Hiss","S Z","Consonant",.10,0,.24,.13,.14,0,0);
            Variant(result,"Hush","CH SH JH ZH","Consonant",.17,.34,.02,.22,.22,0,0);
            // OW and AW glide into Round. Keep the opening early in the
            // vowel, then lift the lower rim as the corners draw together.
            RoundedLip(result,"Round",.46,.60,.18);
            RoundedLip(result,"MidRound",.09,.34,.065);
            result.Poses["MidRound"]["upperLipRaise"]=.085;
            result.Poses["BackOpen"]["cornerNarrow"]=.18;
            RoundedLip(result,"ShortU",.17,.22,.07);
            RoundedLip(result,"Glide",.32,.50,.13);
            return result;
        }
        private static void RoundedLip(VisemeProfile profile,string name,double lift,double narrow,double curl)
        {
            var pose=profile.Poses[name];
            pose["lowerLipDepress"]=0;
            pose["lowerLipUp"]=lift;
            pose["cornerNarrow"]=narrow;
            pose["lowerLipRollOut"]=curl;
        }
        private static void Variant(VisemeProfile profile,string name,string phones,string source,
            double jaw,double round,double stretch,double up,double tip,double down,double forward)
        {
            var pose=new Dictionary<string,double>(profile.Poses[source]);
            pose["jawOpen"]=jaw;pose["lipRound"]=round;pose["lipStretch"]=stretch;
            pose["tongueUp"]=up;pose["tongueTipUp"]=tip;pose["tongueDown"]=down;pose["tongueOut"]=forward;
            pose["lipPurse"]=round*.56;pose["mouthCornerPull"]=stretch*.35;
            pose["upperLipDown"]=round*.30;pose["lowerLipDepress"]=jaw*.32;
            profile.Poses.Add(name,pose);
            foreach(string phone in phones.Split(' '))profile.Phonemes[phone]=name;
        }
        private static void Detail(VisemeProfile profile, string pose, params double[] weights)
        {
            string[] channels = { "upperLipRaise", "lowerLipDepress", "upperLipRollIn", "lowerLipRollIn", "lipPress", "lipPurse", "mouthCornerPull", "mouthCornerDepress" };
            for (int i=0;i<channels.Length;++i) profile.Poses[pose][channels[i]]=weights[i];
        }
        private static void Add(VisemeProfile profile,string name,string phones,params double[] weights)
        {
            string[] channels = { "jawOpen","lipClose","lipRound","lipStretch","tongueUp","lowerLipBite" }; var pose = new Dictionary<string,double>();
            for (int i=0;i<channels.Length;++i) pose.Add(channels[i],weights[i]); profile.Poses.Add(name,pose);
            foreach (string phone in phones.Split(' ')) profile.Phonemes[phone] = name;
        }
    }
}
