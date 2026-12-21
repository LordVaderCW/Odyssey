// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using Odyssey.Classes.Systems.Dialogue.Alignment;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Script;

namespace Odyssey.Classes.Systems.Dialogue.Expressions
{
    /// <summary>Optional recording-wide override of screenplay pose durations, in seconds.</summary>
    public sealed class DirectionTimingSettings
    {
        /// <summary>Use recording timing instead of individual screenplay timings.</summary>
        public bool Enabled { get; set; }
        /// <summary>Time to enter the pose.</summary>
        public double Transition { get; set; }
        /// <summary>Time at the completed pose.</summary>
        public double Hold { get; set; }
        /// <summary>Time to return to neutral.</summary>
        public double Release { get; set; }
        /// <summary>Creates a measured, readable pose envelope.</summary>
        public DirectionTimingSettings() { Transition = .6; Hold = 1.2; Release = .8; }
        /// <summary>Rejects non-finite or unsupported durations.</summary>
        public void Validate()
        {
            var values = new[] { Transition, Hold, Release };
            for (int i = 0; i < values.Length; ++i)
                if (Double.IsNaN(values[i]) || Double.IsInfinity(values[i]) || values[i] > 60 || values[i] < (i == 1 ? 0 : .001))
                    throw new ArgumentException("Direction times are seconds: A/C 0.001-60.000; B 0.000-60.000.");
        }
    }
    /// <summary>Compiles bounded screenplay gaze and emotion cues into editable facial controls.</summary>
    public static class LipSyncDirectionAuthoring
    {
        private const string OwnerPrefix = "ODYSSEY_direction_";

        /// <summary>Returns a read-only sampling view separating generated directions from speech/manual performance. The source animation is never modified.</summary>
        public static FacialAnimation Partition(FacialAnimation animation, bool directions, IDictionary<string,double> preview)
        {
            if (animation == null) return null;
            var owned = new HashSet<string>();
            foreach (var control in FacialLayerAuthoring.Controls)
            {
                if (!animation.Curves.Exists(delegate(FacialCurve c) { return c.Channel == OwnerPrefix + control.Positive.Id; })) continue;
                string[] names = FacialLayerAuthoring.ControlChannels(control);
                bool edited = animation.Curves.Exists(delegate(FacialCurve c) { return Array.IndexOf(names,c.Channel)>=0 && (c.Manual || c.Locked); });
                if (preview != null && (preview.ContainsKey(control.Positive.WeightChannel) || (control.Negative != null && preview.ContainsKey(control.Negative.WeightChannel)))) edited=true;
                if (!edited) foreach(string name in names) owned.Add(name);
            }
            var result=new FacialAnimation { Duration=animation.Duration, FramesPerSecond=animation.FramesPerSecond };
            bool hasLayers=FacialLayerAuthoring.HasLayers(animation);
            foreach(var curve in animation.Curves)
            {
                bool configuration=curve.Channel.StartsWith("ODYSSEY_influence_",StringComparison.Ordinal)||curve.Channel==DisabledChannel;
                if(configuration || (owned.Contains(curve.Channel)==directions && !(hasLayers&&curve.RigBaked&&!curve.Manual))) result.Curves.Add(curve);
            }
            return result;
        }
        private const double DefaultTransition = .45, DefaultSnap = .25, DefaultRelease = .45;
        /// <summary>Metadata tracks stored with the recording; values use normalized seconds.</summary>
        public static string[] TimingChannels { get { return new[] { "ODYSSEY_direction_timing_enabled", "ODYSSEY_direction_timing_A", "ODYSSEY_direction_timing_B", "ODYSSEY_direction_timing_C" }; } }
        /// <summary>Reads the optional recording override; older recordings use screenplay timing.</summary>
        public static DirectionTimingSettings ReadTiming(FacialAnimation animation)
        {
            var settings = new DirectionTimingSettings(); if (animation == null) return settings;
            var names = TimingChannels; settings.Enabled = animation.Evaluate(names[0], 0) >= .5;
            for (int i = 1; i < names.Length; ++i)
            {
                var curve = animation.Curves.Find(delegate(FacialCurve c) { return c.Channel == names[i]; });
                if (curve == null) continue; double value = Math.Round(curve.Evaluate(0) * 60, 3);
                if (i == 1) settings.Transition = value; else if (i == 2) settings.Hold = value; else settings.Release = value;
            }
            settings.Validate(); return settings;
        }
        /// <summary>Creates persistent metadata for an undoable timing edit.</summary>
        public static List<FacialCurve> TimingCurves(DirectionTimingSettings settings)
        {
            settings.Validate(); var curves = new List<FacialCurve>(); var names = TimingChannels;
            var values = new[] { settings.Enabled ? 1.0 : 0, settings.Transition / 60, settings.Hold / 60, settings.Release / 60 };
            for (int i = 0; i < names.Length; ++i) { var curve = new FacialCurve { Channel = names[i], Manual = true }; curve.Keys.Add(new FacialKey { Value = values[i], Interpolation = FacialInterpolation.Constant }); curves.Add(curve); }
            return curves;
        }
        /// <summary>Persistent recording switch. Absence means directions are enabled for older recordings.</summary>
        public const string DisabledChannel = "ODYSSEY_directions_disabled";
        /// <summary>Whether generated screenplay directions contribute to preview and export.</summary>
        public static bool Enabled(FacialAnimation animation)
        { return animation == null || animation.Evaluate(DisabledChannel, 0) < .5; }
        /// <summary>Generated control channels to mute; manually edited or locked controls remain independent.</summary>
        public static HashSet<string> MutedChannels(FacialAnimation animation)
        {
            var result = new HashSet<string>();
            if (Enabled(animation)) return result;
            var curves = new Dictionary<string, FacialCurve>();
            foreach (var curve in animation.Curves) curves[curve.Channel] = curve;
            foreach (var control in FacialLayerAuthoring.Controls)
            {
                if (!curves.ContainsKey(OwnerPrefix + control.Positive.Id)) continue;
                var names = FacialLayerAuthoring.ControlChannels(control); bool manual = false;
                foreach (string name in names) { FacialCurve curve; if (curves.TryGetValue(name, out curve) && (curve.Manual || curve.Locked)) manual = true; }
                if (!manual) foreach (string name in names) result.Add(name);
            }
            return result;
        }
        private static readonly string[] Ids = {
            "Eyes_eyeLookRightL", "Eyes_eyeLookRightR", "Eyes_eyeLookUpL", "Eyes_eyeLookUpR",
            "HeadDirection_Lookright", "HeadDirection_Lookup", "Brows_browRaiseInL", "Brows_browRaiseInR",
            "Eyelids_eyeSquintInnerL", "Eyelids_eyeSquintInnerR", "Mouth_mouthCornerPullL", "Mouth_mouthCornerPullR" };

        /// <summary>Replaces only this compiler's unedited tracks; manual and locked controls take precedence.</summary>
        /// <returns>Review messages for unresolved targets, unsupported prose and cues exceeding the matched line.</returns>
        public static List<string> Apply(FacialAnimation animation, IList<DialogueLine> screenplay, DialogueAudioMatchReport report, CancellationToken cancellation)
        {
            if (animation == null || screenplay == null || report == null || String.IsNullOrWhiteSpace(report.SelectedCharacter)) throw new ArgumentException("Directions require animation, screenplay and a selected character.");
            var warnings = new List<string>();
            var recordingTiming = ReadTiming(animation);
            var controls = new List<FacialControlDefinition>();
            foreach (string id in Ids)
            {
                FacialControlDefinition found = null;
                foreach (var control in FacialLayerAuthoring.Controls) if (control.Positive.Id == id) found = control;
                if (found == null) throw new InvalidOperationException("Missing direction control: " + id);
                controls.Add(found);
            }
            foreach (var control in FacialLayerAuthoring.Controls) if (!controls.Contains(control)) controls.Add(control);
            var draft = new FacialAnimation { Duration = animation.Duration, FramesPerSecond = animation.FramesPerSecond };
            var touched = new HashSet<int>();
            foreach (var match in report.Matches)
            {
                cancellation.ThrowIfCancellationRequested();
                if (!String.Equals(match.Character, report.SelectedCharacter, StringComparison.OrdinalIgnoreCase)) continue;
                DialogueLine line = null;
                foreach (var candidate in screenplay) if (candidate.Id == match.DialogueId) { line = candidate; break; }
                if (line == null || String.IsNullOrEmpty(line.Direction)) continue;
                var briefs = Regex.Split(line.Direction, @"LipSync Directions:\s*", RegexOptions.IgnoreCase);
                double cursor = match.Start, limit = animation.Duration;
                // Acting may settle through the following pause, but never crosses the next matched line.
                foreach (var following in report.Matches)
                    if (following.Start > match.Start) limit = Math.Min(limit, following.Start);
                double actionLimit = Math.Max(match.Start, limit - Math.Min(DefaultRelease, (limit - match.Start) * .4));
                var pose = new double[controls.Count];
                var lineTouched = new HashSet<int>();
                for (int b = 1; b < briefs.Length; ++b)
                {
                    string[] tokens = briefs[b].Trim().TrimEnd('|').Split('|');
                    if (tokens.Length < 2 || !String.Equals(tokens[0].Trim(), match.Character, StringComparison.OrdinalIgnoreCase))
                    { warnings.Add("Malformed or mismatched LipSync Directions for " + match.Text); continue; }
                    bool eyesOnly = false, faceOnly = false; double transition = DefaultTransition;
                    for (int i = 1; i < tokens.Length; ++i)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        string token = tokens[i].Trim();
                        string lower = token.ToLowerInvariant();
                        if (lower == "looks" || lower == "look" || lower == "stares" || lower == "stare") { eyesOnly = false; faceOnly = false; continue; }
                        if (lower == "eyes" || lower == "gaze") { eyesOnly = true; faceOnly = false; continue; }
                        if (lower == "face" || lower == "pose") { faceOnly = true; continue; }
                        if (lower == "snaps" || lower == "snap") { transition = DefaultSnap; continue; }
                        double[] unusedTiming;
                        if (Timing(token, out unusedTiming)) throw new FormatException("A/B/C timing must follow a pose, separated by |.");
                        var duration = Regex.Match(lower, @"\A(\d+(?:\.\d+)?)\s*(?:s|sec|seconds?)\z");
                        if (duration.Success)
                        {
                            double seconds = Double.Parse(duration.Groups[1].Value, CultureInfo.InvariantCulture);
                            if (seconds <= 0 || seconds > 60) throw new FormatException("Direction holds must be greater than zero and at most 60 seconds.");
                            double end = Math.Min(actionLimit, cursor + seconds);
                            if (cursor + seconds > actionLimit) warnings.Add("Direction hold clipped to the matched line: " + match.Text);
                            Write(draft, controls, lineTouched, pose, end); cursor = end; continue;
                        }
                        bool recognized = false;
                        var next = (double[])pose.Clone();
                        if (token.Contains("%"))
                        {
                            var updates = new Dictionary<int, double>();
                            recognized = ExplicitControls(token, controls, updates);
                            if (recognized)
                            {
                                // Consecutive named strengths describe one combined pose.
                                while (i + 1 < tokens.Length && tokens[i + 1].Contains("%"))
                                { if (!ExplicitControls(tokens[i + 1].Trim(), controls, updates)) break; ++i; }
                                foreach (var update in updates) { next[update.Key] = update.Value; lineTouched.Add(update.Key); }
                            }
                        }
                        // Concrete axes only. A person's name is never guessed to be a world-space gaze target.
                        var gaze = Regex.Match(lower, @"\A(?:(?:looks?|stares?|gaze|eyes|snaps?)\s+)?(left|right|up|down|neutral|forward|centre|center)\z");
                        if (gaze.Success && !faceOnly)
                        {
                            string axis = gaze.Groups[1].Value;
                            next[0] = next[1] = axis == "left" ? -.25 : axis == "right" ? .25 : 0;
                            next[2] = next[3] = axis == "down" ? -.20 : axis == "up" ? .20 : 0;
                            for (int k = 0; k < 4; ++k) lineTouched.Add(k);
                            if (!eyesOnly) { next[4] = next[0] * .32; next[5] = next[2] * .25; lineTouched.Add(4); lineTouched.Add(5); }
                            recognized = true;
                        }
                        string emotion = lower;
                        if (emotion == "anger" || emotion == "angry" || emotion == "disgruntled" || emotion == "squint" || emotion == "happy" || emotion == "smiling" || emotion == "smile" || emotion == "sad" || emotion == "calm" || (faceOnly && emotion == "neutral"))
                        {
                            bool angry = emotion == "anger" || emotion == "angry" || emotion == "disgruntled";
                            bool happy = emotion == "happy" || emotion == "smiling" || emotion == "smile";
                            next[6] = next[7] = angry ? -.22 : emotion == "sad" ? .16 : 0;
                            next[8] = next[9] = angry ? .14 : emotion == "squint" ? .18 : happy ? .05 : 0;
                            next[10] = next[11] = happy ? .14 : 0;
                            for (int k = 6; k < Ids.Length; ++k) lineTouched.Add(k);
                            recognized = true;
                        }
                        if (!recognized) { warnings.Add("Direction needs authoring (no automatic target resolution): " + token + " [" + match.Text + "]"); continue; }
                        double[] timing = null;
                        if (i + 1 < tokens.Length && Timing(tokens[i + 1].Trim(), out timing)) ++i;
                        if (recordingTiming.Enabled)
                        {
                            timing = new[] { recordingTiming.Transition, recordingTiming.Hold, recordingTiming.Release };
                            if (i + 1 < tokens.Length && Regex.IsMatch(tokens[i + 1].Trim(), @"\A\d+(?:\.\d+)?\s*(?:s|sec|seconds?)\z", RegexOptions.IgnoreCase)) ++i;
                        }
                        if (timing != null)
                        {
                            // Preserve authored movement speeds. Trim only the hold at a speaking boundary.
                            double available = limit - cursor, attack = timing[0], hold = timing[1], release = timing[2];
                            if (attack + release > available + 1e-9)
                            {
                                warnings.Add("Direction timing cannot fit A + C; pose skipped rather than accelerated: " + match.Text);
                                break;
                            }
                            if (attack + hold + release > available + 1e-9)
                            { hold = Math.Max(0, available - attack - release); warnings.Add("Direction hold shortened to fit A/B/C timing in the matched line: " + match.Text); }
                            var cue=new FacialDirectionCue{Character=match.Character,DialogueId=match.DialogueId,Start=cursor,Transition=attack,Hold=hold,Release=release};
                            foreach(int k in lineTouched){cue.From[controls[k].Positive.Id]=pose[k];cue.Pose[controls[k].Positive.Id]=next[k];}
                            draft.DirectionCues.Add(cue);
                            foreach (int k in lineTouched)
                                if (!touched.Contains(k)) { Key(draft, controls[k], 0, 0); Key(draft, controls[k], animation.Duration, 0); touched.Add(k); }
                            Write(draft, controls, lineTouched, pose, cursor);
                            cursor += attack; Write(draft, controls, lineTouched, next, cursor);
                            cursor += hold; Write(draft, controls, lineTouched, next, cursor);
                            cursor = Math.Min(limit, cursor + release); pose = new double[controls.Count];
                            Write(draft, controls, lineTouched, pose, cursor);
                            transition = DefaultTransition; continue;
                        }
                        if (cursor >= actionLimit) { warnings.Add("Direction sequence exceeds the matched line: " + match.Text); break; }
                        double target = Math.Min(actionLimit, cursor + transition);
                        foreach (int k in lineTouched)
                            if (!touched.Contains(k)) { Key(draft, controls[k], 0, 0); Key(draft, controls[k], animation.Duration, 0); touched.Add(k); }
                        Write(draft, controls, lineTouched, pose, cursor);
                        Write(draft, controls, lineTouched, next, target);
                        pose = next; cursor = target; transition = DefaultTransition;
                    }
                }
                if (lineTouched.Count > 0)
                {
                    // Reset by the line boundary, without extending acting into another speaker's turn.
                    double release = Math.Max(cursor, actionLimit);
                    Write(draft, controls, lineTouched, pose, Math.Min(release, limit));
                    Write(draft, controls, lineTouched, new double[controls.Count], limit);
                }
            }
            foreach (var control in controls)
            {
                cancellation.ThrowIfCancellationRequested();
                string owner = OwnerPrefix + control.Positive.Id;
                string[] names = FacialLayerAuthoring.ControlChannels(control);
                bool owned = animation.Curves.Exists(delegate(FacialCurve curve) { return curve.Channel == owner; });
                bool generated = draft.Curves.Exists(delegate(FacialCurve curve) { return curve.Channel == control.Positive.WeightChannel; });
                if (!owned && !generated) continue;
                bool protectedControl = animation.Curves.Exists(delegate(FacialCurve curve) { return Array.IndexOf(names, curve.Channel) >= 0 && (curve.Manual || curve.Locked); });
                if (protectedControl) { if (generated) warnings.Add("Kept manual or locked control: " + control.Name); continue; }
                animation.Curves.RemoveAll(delegate(FacialCurve curve) { return curve.Channel == owner || Array.IndexOf(names, curve.Channel) >= 0; });
                if (!generated) continue;
                foreach (var curve in draft.Curves) if (Array.IndexOf(names, curve.Channel) >= 0) { curve.Manual = false; animation.Curves.Add(curve); }
                var marker = new FacialCurve { Channel = owner };
                marker.Keys.Add(new FacialKey { Time = 0, Value = 1, Interpolation = FacialInterpolation.Constant });
                animation.Curves.Add(marker);
            }
            animation.DirectionCues=draft.DirectionCues;
            animation.Validate(); return warnings;
        }
        private static bool Timing(string token, out double[] timing)
        {
            timing = null;
            var match = Regex.Match(token, @"\A(?:TIMING\s+)?A\s*=\s*(\d+(?:\.\d{1,3})?)\s+B\s*=\s*(\d+(?:\.\d{1,3})?)\s+C\s*=\s*(\d+(?:\.\d{1,3})?)\z", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                if (Regex.IsMatch(token, @"\A(?:TIMING\b|[ABC]\s*=)", RegexOptions.IgnoreCase))
                    throw new FormatException("Use A=0.600 B=1.200 C=0.800: seconds with at most three decimal places.");
                return false;
            }
            timing = new double[3];
            for (int i = 0; i < 3; ++i)
            {
                double value;
                if (!Double.TryParse(match.Groups[i + 1].Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) || value > 60 || value < (i == 1 ? 0 : .001))
                    throw new FormatException("A/C must be 0.001-60.000 seconds; B must be 0.000-60.000 seconds.");
                timing[i] = value;
            }
            return true;
        }
        private static string Normalized(string value)
        { return Regex.Replace(value, "[^a-zA-Z0-9]", "").ToLowerInvariant().Replace("headposition", "neckposition"); }
        private static bool ExplicitControls(string text, IList<FacialControlDefinition> controls, Dictionary<int,double> updates)
        {
            var clauses = Regex.Matches(text, @"([A-Za-z][A-Za-z0-9_() /-]*?)\s+(-?\d+(?:\.\d+)?)\s*%");
            if (clauses.Count == 0) return false;
            var parsed = new Dictionary<int,double>(); int end = 0;
            foreach (Match clause in clauses)
            {
                if (text.Substring(end, clause.Index-end).Trim(' ', '\t', ',', ';').Length != 0) return false;
                end = clause.Index + clause.Length;
                double strength;
                if (!Double.TryParse(clause.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out strength) || strength < 0 || strength > 100)
                    throw new FormatException("Facial control strengths must be between 0% and 100%.");
                string name = Normalized(clause.Groups[1].Value); int index = -1; double sign = 1;
                var bothEyes = Regex.Match(name, @"\Aeyeseyelookboth(left|right|up|down)\z");
                if (bothEyes.Success)
                {
                    string direction = bothEyes.Groups[1].Value;
                    string axis = direction == "left" || direction == "right" ? "Eyes_eyeLookRight" : "Eyes_eyeLookUp";
                    double value = (direction == "left" || direction == "down" ? -1 : 1) * strength / 100;
                    foreach (string side in new[] { "L", "R" })
                        for (int c = 0; c < controls.Count; ++c)
                            if (controls[c].Positive.Id == axis + side) AddExplicitStrength(parsed, updates, c, value);
                    continue;
                }
                for (int c = 0; c < controls.Count; ++c)
                    foreach (var layer in new[] { controls[c].Positive, controls[c].Negative })
                        if (layer != null && (name == Normalized(layer.Id) || name == Normalized(layer.Group + " " + layer.Name)))
                        { index = c; sign = layer == controls[c].Positive ? 1 : -1; }
                if (index < 0) return false;
                AddExplicitStrength(parsed, updates, index, sign * strength / 100);
            }
            if (text.Substring(end).Trim(' ', '\t', ',', ';').Length != 0) return false;
            foreach (var pair in parsed) updates.Add(pair.Key, pair.Value);
            return true;
        }
        private static void AddExplicitStrength(Dictionary<int,double> parsed, Dictionary<int,double> updates, int index, double value)
        {
            if (parsed.ContainsKey(index) || updates.ContainsKey(index)) throw new FormatException("Specify one strength per facial control in a combined pose.");
            parsed.Add(index, value);
        }
        private static void Write(FacialAnimation animation, IList<FacialControlDefinition> controls, HashSet<int> touched, double[] pose, double time)
        { foreach (int i in touched) Key(animation, controls[i], time, pose[i]); }
        private static void Key(FacialAnimation animation, FacialControlDefinition control, double time, double value)
        { FacialLayerAuthoring.SetControlKey(animation, control, time, control.Negative == null ? value : .5 + .5 * value, true, FacialInterpolation.SmoothStep); }
    }
}
