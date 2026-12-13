// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Dialogue.Characters
{
    /// <summary>One abstract-to-character control mapping. Multiple mappings may share a source.</summary>
    public sealed class FacialRigBinding
    {
        /// <summary>Initializes a normalized identity mapping.</summary>
        public FacialRigBinding() { Source = ""; Target = ""; Scale = 1; Minimum = 0; Maximum = 1; }
        /// <summary>Abstract Odyssey facial channel.</summary>
        public string Source { get; set; }
        /// <summary>Actual character control name, supplied by the rig author.</summary>
        public string Target { get; set; }
        /// <summary>Character-specific multiplicative calibration.</summary>
        public double Scale { get; set; }
        /// <summary>Character-specific neutral offset.</summary>
        public double Offset { get; set; }
        /// <summary>Whether to replace the normalized input with one minus input.</summary>
        public bool Invert { get; set; }
        /// <summary>Minimum legal target control value.</summary>
        public double Minimum { get; set; }
        /// <summary>Maximum legal target control value.</summary>
        public double Maximum { get; set; }
    }
    /// <summary>Engine-independent character rig calibration, with no assumed MetaHuman control names.</summary>
    public sealed class FacialRigProfile
    {
        /// <summary>Creates an empty version-one profile.</summary>
        public FacialRigProfile() { Format = "orig"; Version = 1; Name = "Custom rig"; TargetSystem = "Custom"; Bindings = new List<FacialRigBinding>(); Bones = new List<FacialBoneReference>(); }
        /// <summary>Resource discriminator.</summary>
        public string Format { get; set; }
        /// <summary>Schema version.</summary>
        public int Version { get; set; }
        /// <summary>Character/rig display name.</summary>
        public string Name { get; set; }
        /// <summary>Informational rig system name, such as MorphTargets, Skeletal or MetaHuman.</summary>
        public string TargetSystem { get; set; }
        /// <summary>Independent control bindings. Target names must be unique.</summary>
        public List<FacialRigBinding> Bindings { get; set; }
        /// <summary>Optional semantic bone map. Version-one resources without this field retain an empty list. It is not a character DNA deformation solver.</summary>
        public List<FacialBoneReference> Bones { get; set; }
        /// <summary>Checks finite calibration values, constraints and target uniqueness.</summary>
        public void Validate()
        {
            if (Format != "orig" || Version != 1 || String.IsNullOrEmpty(Name) || String.IsNullOrEmpty(TargetSystem) || Bindings == null || Bindings.Count > 4096) throw new FormatException("Invalid rig profile.");
            var targets = new HashSet<string>(StringComparer.Ordinal);
            foreach (var b in Bindings)
                if (b == null || String.IsNullOrEmpty(b.Source) || String.IsNullOrEmpty(b.Target) || !targets.Add(b.Target) || !Finite(b.Scale) || !Finite(b.Offset) || !Finite(b.Minimum) || !Finite(b.Maximum) || b.Minimum > b.Maximum)
                    throw new FormatException("Invalid or conflicting rig binding.");
            if (Bones == null || Bones.Count > 4096) throw new FormatException("Invalid bone reference list.");
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var bone in Bones)
            {
                if (bone == null || String.IsNullOrEmpty(bone.Name) || !names.Add(bone.Name) || String.IsNullOrEmpty(bone.Region) ||
                    (bone.Side != "L" && bone.Side != "R" && bone.Side != "C") || bone.Controls == null || bone.Controls.Count > 256)
                    throw new FormatException("Invalid semantic bone reference.");
                foreach (string control in bone.Controls) if (!targets.Contains(control)) throw new FormatException("Bone reference names an unbound control.");
            }
        }
        /// <summary>Maps sampled abstract controls into calibrated, bounded target values.</summary>
        public Dictionary<string,double> Evaluate(Animation.FacialAnimation animation, double seconds)
        {
            if (animation == null) throw new ArgumentNullException("animation"); Validate();
            var result = new Dictionary<string,double>(StringComparer.Ordinal);
            foreach (var b in Bindings)
            {
                double value = animation.Evaluate(b.Source, seconds); if (b.Invert) value = 1-value;
                result.Add(b.Target, Math.Max(b.Minimum,Math.Min(b.Maximum,value*b.Scale+b.Offset)));
            }
            return result;
        }
        private static bool Finite(double x) { return !Double.IsNaN(x) && !Double.IsInfinity(x); }
    }
}
