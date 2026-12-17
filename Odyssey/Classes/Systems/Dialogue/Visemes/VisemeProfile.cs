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
        public string Resolve(string phoneme) { string value; return phoneme != null && Phonemes.TryGetValue(phoneme, out value) ? value : "Neutral"; }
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
            Add(result,"Bite","F V",0.15,0,0,0.15,0,1);
            Add(result,"Round","UW UH OW W R",0.3,0,0.9,0,0,0);
            Add(result,"Wide","IY IH EY Y",0.3,0,0,0.8,0,0);
            Add(result,"Open","AA AE AH AO AW AY EH ER OY",0.85,0,0.1,0.2,0,0);
            Add(result,"Tongue","T D N L TH DH",0.25,0,0,0.15,0.8,0);
            Add(result,"Consonant","CH DH G HH JH K NG S SH Z ZH",0.2,0,0,0.2,0,0);
            result.Phonemes["DH"] = "Tongue";
            Detail(result,"Closed",0,0,.22,.28,.65,0,0,0);
            Detail(result,"Bite",.12,0,0,.35,.1,0,0,0);
            Detail(result,"Round",.05,.08,0,0,0,.55,0,0);
            Detail(result,"Wide",.15,.12,0,0,0,0,.25,0);
            Detail(result,"Open",.2,.3,0,0,0,.05,.05,0);
            Detail(result,"Tongue",.1,.08,0,0,0,0,.05,0);
            Detail(result,"Consonant",.08,.07,0,0,0,0,.08,0);
            // Upper lip lowering is independent of rolling/thinning the lip surface.
            result.Poses["Closed"]["upperLipDown"] = .4;
            result.Poses["Round"]["upperLipDown"] = .3;
            result.Poses["Consonant"]["upperLipDown"] = .12;
            return result;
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
