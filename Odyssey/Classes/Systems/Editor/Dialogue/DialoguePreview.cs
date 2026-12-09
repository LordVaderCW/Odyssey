// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.ObjectModel;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Manual conversation traversal for editor previews. Never evaluates conditions or executes action scripts.</summary>
    /// <remarks>The host explicitly chooses every edge. Choices include conditional branches whose runtime availability is unknown.</remarks>
    public sealed class DialoguePreview
    {
        private readonly clsGFF model;
        /// <summary>Current node, or null before choosing a starting edge.</summary>
        public DialogueNodeAddress Current { get; private set; }
        /// <summary>Ordered outgoing choices, including unevaluated conditional links.</summary>
        public ReadOnlyCollection<DialogueLinkAddress> Choices { get; private set; }
        /// <summary>Independent GFF snapshot used by this preview.</summary>
        public clsGFF Model { get { return model; } }
        /// <summary>Creates a stable preview snapshot; later document edits do not alter an active traversal.</summary>
        public DialoguePreview(clsGFF source)
        { if (source == null) throw new ArgumentNullException("source"); model = new clsGFF(source.ToByteArray("DLG", false), source.GameVersionIndex, false); Restart(); }
        /// <summary>Returns to the ordered starting choices.</summary>
        public void Restart() { Current = null; Choices = DialogueGraph.Links(model, null); }
        /// <summary>Follows a selected edge, including cycles; one call advances exactly one node.</summary>
        public void Choose(int index)
        { if (index < 0 || index >= Choices.Count) throw new ArgumentOutOfRangeException("index"); var link = Choices[index]; var target = DialogueGraph.Node(model, link.TargetIsEntry, link.TargetIndex); var choices = DialogueGraph.Links(model, target); Current = target; Choices = choices; }
    }
}
