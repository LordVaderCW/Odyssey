// Odyssey SDK: clsDialogueAnimationEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    /// <summary>Provides dialogue animation editor functionality in the Odyssey.Classes.Systems.Editor.Dialogue namespace.</summary>
    public sealed class clsDialogueAnimationEditor
    {
        /// <summary>Stores the default animations.</summary>
        private static readonly
            ReadOnlyCollection<DialogueAnimationDefinition>
            _defaultAnimations = BuildDefaultCatalogue();

        /// <summary>Stores the animations.</summary>
        private readonly List<DialogueAnimationDefinition>
            _animations;

        /// <summary>Stores the animations by number.</summary>
        private readonly Dictionary<int, DialogueAnimationDefinition>
            _animationsByNumber;

        /// <summary>Stores the animations by name.</summary>
        private readonly Dictionary<string, DialogueAnimationDefinition>
            _animationsByName;

        /// <summary>Stores the animation number.</summary>
        private int _animationNumber = -1;

        /// <summary>Stores the participant.</summary>
        private string _participant = String.Empty;

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsDialogueAnimationEditor</c>.</summary>
        public clsDialogueAnimationEditor()
        {
            _animations =
                new List<DialogueAnimationDefinition>();

            _animationsByNumber =
                new Dictionary<int, DialogueAnimationDefinition>();

            _animationsByName =
                new Dictionary<string, DialogueAnimationDefinition>(
                    StringComparer.OrdinalIgnoreCase);

            ResetCatalogue();
        }

        /// <summary>Initializes a new instance of <c>clsDialogueAnimationEditor</c>.</summary>
        /// <param name="animationNumber">The animation number value.</param>
        /// <param name="participant">The participant value.</param>
        public clsDialogueAnimationEditor(
            int animationNumber,
            string participant)
            : this()
        {
            SetEntry(animationNumber, participant);
        }

        /// <summary>Initializes a new instance of <c>clsDialogueAnimationEditor</c>.</summary>
        /// <param name="animationName">The animation name value.</param>
        /// <param name="participant">The participant value.</param>
        public clsDialogueAnimationEditor(
            string animationName,
            string participant)
            : this()
        {
            SetEntry(animationName, participant);
        }

        #endregion

        #region Properties

        /// <summary>Gets or sets the animation number.</summary>
        public int AnimationNumber
        {
            get
            {
                return _animationNumber;
            }
            set
            {
                ValidateAnimationNumber(value);

                _animationNumber = value;
            }
        }

        /// <summary>Gets or sets the participant.</summary>
        public string Participant
        {
            get
            {
                return _participant;
            }
            set
            {
                _participant = value == null
                    ? String.Empty
                    : value.Trim();
            }
        }

        /// <summary>Gets the animation name.</summary>
        public string AnimationName
        {
            get
            {
                if (!HasAnimation)
                {
                    return String.Empty;
                }

                return GetAnimationName(
                    _animationNumber);
            }
        }

        /// <summary>Gets the selected animation.</summary>
        public DialogueAnimationDefinition SelectedAnimation
        {
            get
            {
                return GetAnimation(_animationNumber);
            }
        }

        /// <summary>Gets whether this object has animation.</summary>
        public bool HasAnimation
        {
            get
            {
                return IsValidAnimationNumber(
                    _animationNumber);
            }
        }

        /// <summary>Gets whether this object has participant.</summary>
        public bool HasParticipant
        {
            get
            {
                return IsValidParticipant(
                    _participant);
            }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return HasAnimation &&
                    HasParticipant;
            }
        }

        /// <summary>Gets whether the known animation condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKnownAnimation
        {
            get
            {
                return ContainsAnimation(
                    _animationNumber);
            }
        }

        /// <summary>Gets whether the custom animation condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCustomAnimation
        {
            get
            {
                return HasAnimation &&
                    !IsKnownAnimation;
            }
        }

        /// <summary>Gets the animation count.</summary>
        public int AnimationCount
        {
            get
            {
                return _animations.Count;
            }
        }

        /// <summary>Gets the default animation count.</summary>
        public int DefaultAnimationCount
        {
            get
            {
                return _defaultAnimations.Count;
            }
        }

        /// <summary>Gets whether this object has animations.</summary>
        public bool HasAnimations
        {
            get
            {
                return _animations.Count > 0;
            }
        }

        /// <summary>Gets the animations.</summary>
        public IList<DialogueAnimationDefinition> Animations
        {
            get
            {
                return new List<DialogueAnimationDefinition>(
                    _animations).AsReadOnly();
            }
        }

        #endregion

        #region Default Animation Catalogue

        /// <summary>Builds default catalogue.</summary>
        /// <returns>The value of <c>animations.AsReadOnly()</c>.</returns>
        private static
            ReadOnlyCollection<DialogueAnimationDefinition>
            BuildDefaultCatalogue()
        {
            List<DialogueAnimationDefinition> animations =
                new List<DialogueAnimationDefinition>();

            animations.Add(
                new DialogueAnimationDefinition(
                    "Activate", 10127));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Bow", 10035));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Choke", 10150));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Collapse choking", 10221));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Collapse knockout", 10222));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Dead", 10006));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Drunk", 10058));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Fall slowly (center)", 10224));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Fall slowly (right)", 10223));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Flirt", 10120));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Force jump", 10220));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Greeting", 10029));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Horror", 10124));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Inject", 10070));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Kneel talk angry", 10163));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Kneel talk sad", 10164));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Listen", 10030));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Listen injured", 10155));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Pause", 10149));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Persuade", 10126));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Prone", 10139));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Pushed back", 10219));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Ready", 10148));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Salute", 10034));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Scratch head", 10055));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Sleep", 10137));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk forceful", 10040));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk injured", 10154));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk laughing", 10041));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk normal", 10038));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk pleading", 10039));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Talk sad", 10042));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Taunt", 10028));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Use computer", 10125));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Use computer (loop)", 10121));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Victory", 10044));

            animations.Add(
                new DialogueAnimationDefinition(
                    "Worship", 10033));

            return animations.AsReadOnly();
        }

        /// <summary>Gets default animations.</summary>
        /// <returns>The value of <c>_defaultAnimations</c>.</returns>
        public static IList<DialogueAnimationDefinition>
            GetDefaultAnimations()
        {
            return _defaultAnimations;
        }

        /// <summary>Resets catalogue.</summary>
        public void ResetCatalogue()
        {
            ClearCatalogue();

            foreach (DialogueAnimationDefinition animation
                in _defaultAnimations)
            {
                AddAnimation(animation);
            }
        }

        #endregion

        #region Catalogue Management

        /// <summary>Adds animation.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="number">The number value.</param>
        public void AddAnimation(
            string name,
            int number)
        {
            AddAnimation(
                new DialogueAnimationDefinition(
                    name,
                    number));
        }

        /// <summary>Adds animation.</summary>
        /// <param name="animation">The animation value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: animation.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: animation.</exception>
        public void AddAnimation(
            DialogueAnimationDefinition animation)
        {
            if (animation == null)
            {
                throw new ArgumentNullException(
                    "animation");
            }

            if (_animationsByNumber.ContainsKey(
                animation.Number))
            {
                throw new ArgumentException(
                    "An animation with this number " +
                    "already exists.",
                    "animation");
            }

            if (_animationsByName.ContainsKey(
                animation.Name))
            {
                throw new ArgumentException(
                    "An animation with this name " +
                    "already exists.",
                    "animation");
            }

            _animations.Add(animation);

            _animationsByNumber.Add(
                animation.Number,
                animation);

            _animationsByName.Add(
                animation.Name,
                animation);
        }

        /// <summary>Attempts to add animation.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="number">The number value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryAddAnimation(
            string name,
            int number)
        {
            if (String.IsNullOrWhiteSpace(name) ||
                !IsValidAnimationNumber(number))
            {
                return false;
            }

            name = name.Trim();

            if (ContainsAnimation(number) ||
                ContainsAnimation(name))
            {
                return false;
            }

            AddAnimation(name, number);

            return true;
        }

        /// <summary>Removes animation.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveAnimation(int number)
        {
            DialogueAnimationDefinition animation;

            if (!_animationsByNumber.TryGetValue(
                number,
                out animation))
            {
                return false;
            }

            _animations.Remove(animation);

            _animationsByNumber.Remove(
                animation.Number);

            _animationsByName.Remove(
                animation.Name);

            return true;
        }

        /// <summary>Removes animation.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool RemoveAnimation(string name)
        {
            DialogueAnimationDefinition animation =
                GetAnimation(name);

            if (animation == null)
            {
                return false;
            }

            return RemoveAnimation(
                animation.Number);
        }

        /// <summary>Clears catalogue.</summary>
        public void ClearCatalogue()
        {
            _animations.Clear();
            _animationsByNumber.Clear();
            _animationsByName.Clear();
        }

        /// <summary>Evaluates the ContainsAnimation predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The value of <c>_animationsByNumber.ContainsKey( number)</c>.</returns>
        public bool ContainsAnimation(int number)
        {
            return _animationsByNumber.ContainsKey(
                number);
        }

        /// <summary>Evaluates the ContainsAnimation predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool ContainsAnimation(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            return _animationsByName.ContainsKey(
                name.Trim());
        }

        #endregion

        #region Animation Lookup

        /// <summary>Gets animation.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The resulting <c>DialogueAnimationDefinition</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public DialogueAnimationDefinition GetAnimation(
            int number)
        {
            DialogueAnimationDefinition animation;

            if (_animationsByNumber.TryGetValue(
                number,
                out animation))
            {
                return animation;
            }

            return null;
        }

        /// <summary>Gets animation.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The resulting <c>DialogueAnimationDefinition</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public DialogueAnimationDefinition GetAnimation(
            string name)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            DialogueAnimationDefinition animation;

            if (_animationsByName.TryGetValue(
                name.Trim(),
                out animation))
            {
                return animation;
            }

            return null;
        }

        /// <summary>Gets animation at.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_animations[index]</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        public DialogueAnimationDefinition GetAnimationAt(
            int index)
        {
            if (index < 0 ||
                index >= _animations.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return _animations[index];
        }

        /// <summary>Attempts to get animation.</summary>
        /// <param name="number">The number value.</param>
        /// <param name="animation">Receives animation when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>_animationsByNumber.TryGetValue( number, out animation)</c>.</returns>
        public bool TryGetAnimation(
            int number,
            out DialogueAnimationDefinition animation)
        {
            return _animationsByNumber.TryGetValue(
                number,
                out animation);
        }

        /// <summary>Attempts to get animation.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="animation">Receives animation when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetAnimation(
            string name,
            out DialogueAnimationDefinition animation)
        {
            animation = null;

            if (String.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            return _animationsByName.TryGetValue(
                name.Trim(),
                out animation);
        }

        /// <summary>Gets animation name.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetAnimationName(int number)
        {
            ValidateAnimationNumber(number);

            DialogueAnimationDefinition animation =
                GetAnimation(number);

            if (animation != null)
            {
                return animation.Name;
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "Custom animation ({0})",
                number);
        }

        /// <summary>Gets animation number.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>animation.Number</c>.</returns>
        /// <exception cref="KeyNotFoundException">An explicit check fails: The specified animation was not found..</exception>
        public int GetAnimationNumber(string name)
        {
            DialogueAnimationDefinition animation =
                GetAnimation(name);

            if (animation == null)
            {
                throw new KeyNotFoundException(
                    "The specified animation was not found.");
            }

            return animation.Number;
        }

        /// <summary>Attempts to get animation number.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="number">Receives number when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetAnimationNumber(
            string name,
            out int number)
        {
            number = -1;

            DialogueAnimationDefinition animation =
                GetAnimation(name);

            if (animation == null)
            {
                return false;
            }

            number = animation.Number;

            return true;
        }

        /// <summary>Gets animation index.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The value of <c>animation == null ? -1 : _animations.IndexOf(animation)</c>.</returns>
        public int GetAnimationIndex(int number)
        {
            DialogueAnimationDefinition animation =
                GetAnimation(number);

            return animation == null
                ? -1
                : _animations.IndexOf(animation);
        }

        /// <summary>Gets animation index.</summary>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>animation == null ? -1 : _animations.IndexOf(animation)</c>.</returns>
        public int GetAnimationIndex(string name)
        {
            DialogueAnimationDefinition animation =
                GetAnimation(name);

            return animation == null
                ? -1
                : _animations.IndexOf(animation);
        }

        #endregion

        #region Catalogue Searching

        /// <summary>Finds animations.</summary>
        /// <param name="searchText">The search text value.</param>
        /// <returns>The resulting <c>IList&lt;DialogueAnimationDefinition&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public IList<DialogueAnimationDefinition>
            FindAnimations(string searchText)
        {
            if (String.IsNullOrWhiteSpace(searchText))
            {
                return Animations;
            }

            searchText = searchText.Trim();

            List<DialogueAnimationDefinition> results =
                new List<DialogueAnimationDefinition>();

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                bool nameMatches =
                    animation.Name.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                bool numberMatches =
                    animation.Number.ToString(
                        CultureInfo.InvariantCulture)
                        .IndexOf(
                            searchText,
                            StringComparison.Ordinal) >= 0;

                if (nameMatches || numberMatches)
                {
                    results.Add(animation);
                }
            }

            return results.AsReadOnly();
        }

        /// <summary>Finds animations by prefix.</summary>
        /// <param name="prefix">The prefix value.</param>
        /// <returns>The resulting <c>IList&lt;DialogueAnimationDefinition&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public IList<DialogueAnimationDefinition>
            FindAnimationsByPrefix(string prefix)
        {
            if (String.IsNullOrWhiteSpace(prefix))
            {
                return Animations;
            }

            prefix = prefix.Trim();

            List<DialogueAnimationDefinition> results =
                new List<DialogueAnimationDefinition>();

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                if (animation.Name.StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(animation);
                }
            }

            return results.AsReadOnly();
        }

        /// <summary>Finds animations by number range.</summary>
        /// <param name="minimum">The minimum value.</param>
        /// <param name="maximum">The maximum value.</param>
        /// <returns>The value of <c>results.AsReadOnly()</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: maximum.</exception>
        public IList<DialogueAnimationDefinition>
            FindAnimationsByNumberRange(
                int minimum,
                int maximum)
        {
            ValidateAnimationNumber(minimum);
            ValidateAnimationNumber(maximum);

            if (maximum < minimum)
            {
                throw new ArgumentOutOfRangeException(
                    "maximum");
            }

            List<DialogueAnimationDefinition> results =
                new List<DialogueAnimationDefinition>();

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                if (animation.Number >= minimum &&
                    animation.Number <= maximum)
                {
                    results.Add(animation);
                }
            }

            return results.AsReadOnly();
        }

        #endregion

        #region Catalogue Enumeration

        /// <summary>Gets animation names.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public string[] GetAnimationNames()
        {
            string[] result =
                new string[_animations.Count];

            for (int i = 0; i < _animations.Count; i++)
            {
                result[i] = _animations[i].Name;
            }

            return result;
        }

        /// <summary>Gets animation numbers.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public int[] GetAnimationNumbers()
        {
            int[] result =
                new int[_animations.Count];

            for (int i = 0; i < _animations.Count; i++)
            {
                result[i] = _animations[i].Number;
            }

            return result;
        }

        /// <summary>Gets animation dictionary.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public Dictionary<int, string>
            GetAnimationDictionary()
        {
            Dictionary<int, string> result =
                new Dictionary<int, string>();

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                result.Add(
                    animation.Number,
                    animation.Name);
            }

            return result;
        }

        /// <summary>Gets animation name dictionary.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public Dictionary<string, int>
            GetAnimationNameDictionary()
        {
            Dictionary<string, int> result =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                result.Add(
                    animation.Name,
                    animation.Number);
            }

            return result;
        }

        #endregion

        #region Catalogue Sorting

        /// <summary>Sorts by name.</summary>
        public void SortByName()
        {
            _animations.Sort(
                delegate(
                    DialogueAnimationDefinition first,
                    DialogueAnimationDefinition second)
                {
                    return StringComparer.OrdinalIgnoreCase.Compare(
                        first.Name,
                        second.Name);
                });
        }

        /// <summary>Sorts by number.</summary>
        public void SortByNumber()
        {
            _animations.Sort(
                delegate(
                    DialogueAnimationDefinition first,
                    DialogueAnimationDefinition second)
                {
                    return first.Number.CompareTo(
                        second.Number);
                });
        }

        #endregion

        #region Animation Selection

        /// <summary>Selects animation.</summary>
        /// <param name="number">The number value.</param>
        public void SelectAnimation(int number)
        {
            AnimationNumber = number;
        }

        /// <summary>Selects animation.</summary>
        /// <param name="name">The name value.</param>
        public void SelectAnimation(string name)
        {
            AnimationNumber =
                GetAnimationNumber(name);
        }

        /// <summary>Selects animation.</summary>
        /// <param name="animation">The animation value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: animation.</exception>
        public void SelectAnimation(
            DialogueAnimationDefinition animation)
        {
            if (animation == null)
            {
                throw new ArgumentNullException(
                    "animation");
            }

            AnimationNumber = animation.Number;
        }

        /// <summary>Selects animation at.</summary>
        /// <param name="index">The index value.</param>
        public void SelectAnimationAt(int index)
        {
            SelectAnimation(
                GetAnimationAt(index));
        }

        /// <summary>Attempts to select animation.</summary>
        /// <param name="input">The input value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySelectAnimation(string input)
        {
            int number;

            if (!TryResolveAnimationNumber(
                input,
                out number))
            {
                return false;
            }

            AnimationNumber = number;

            return true;
        }

        /// <summary>Attempts to select animation.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySelectAnimation(int number)
        {
            if (!IsValidAnimationNumber(number))
            {
                return false;
            }

            AnimationNumber = number;

            return true;
        }

        /// <summary>Clears animation selection.</summary>
        public void ClearAnimationSelection()
        {
            _animationNumber = -1;
        }

        #endregion

        #region Animation Input Parsing

        /// <summary>Attempts to parse animation number.</summary>
        /// <param name="input">The input value.</param>
        /// <param name="number">Receives number when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryParseAnimationNumber(
            string input,
            out int number)
        {
            number = -1;

            if (String.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            int parsedNumber;

            if (!Int32.TryParse(
                input.Trim(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out parsedNumber))
            {
                return false;
            }

            if (!IsValidAnimationNumber(parsedNumber))
            {
                return false;
            }

            number = parsedNumber;

            return true;
        }

        /// <summary>Parses animation number.</summary>
        /// <param name="input">The input value.</param>
        /// <returns>The value of <c>number</c>.</returns>
        /// <exception cref="FormatException">An explicit check fails: The animation number is invalid..</exception>
        public static int ParseAnimationNumber(
            string input)
        {
            int number;

            if (!TryParseAnimationNumber(
                input,
                out number))
            {
                throw new FormatException(
                    "The animation number is invalid.");
            }

            return number;
        }

        /// <summary>Attempts to resolve animation number.</summary>
        /// <param name="input">The input value.</param>
        /// <param name="number">Receives number when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryResolveAnimationNumber(
            string input,
            out int number)
        {
            number = -1;

            if (String.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            if (TryParseAnimationNumber(
                input,
                out number))
            {
                return true;
            }

            return TryGetAnimationNumber(
                input,
                out number);
        }

        /// <summary>Resolves animation number.</summary>
        /// <param name="input">The input value.</param>
        /// <returns>The value of <c>number</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: input.</exception>
        public int ResolveAnimationNumber(
            string input)
        {
            int number;

            if (!TryResolveAnimationNumber(
                input,
                out number))
            {
                throw new ArgumentException(
                    "Enter a valid animation number " +
                    "or a registered animation name.",
                    "input");
            }

            return number;
        }

        #endregion

        #region Participant Management

        /// <summary>Sets participant.</summary>
        /// <param name="participant">The participant value.</param>
        public void SetParticipant(string participant)
        {
            ValidateParticipant(participant);

            _participant = participant.Trim();
        }

        /// <summary>Attempts to set participant.</summary>
        /// <param name="participant">The participant value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetParticipant(string participant)
        {
            if (!IsValidParticipant(participant))
            {
                return false;
            }

            _participant = participant.Trim();

            return true;
        }

        /// <summary>Clears participant.</summary>
        public void ClearParticipant()
        {
            _participant = String.Empty;
        }

        #endregion

        #region Entry Management

        /// <summary>Sets entry.</summary>
        /// <param name="animationNumber">The animation number value.</param>
        /// <param name="participant">The participant value.</param>
        public void SetEntry(
            int animationNumber,
            string participant)
        {
            ValidateAnimationNumber(
                animationNumber);

            ValidateParticipant(
                participant);

            _animationNumber = animationNumber;
            _participant = participant.Trim();
        }

        /// <summary>Sets entry.</summary>
        /// <param name="animationInput">The animation input value.</param>
        /// <param name="participant">The participant value.</param>
        public void SetEntry(
            string animationInput,
            string participant)
        {
            int number =
                ResolveAnimationNumber(
                    animationInput);

            SetEntry(number, participant);
        }

        /// <summary>Attempts to set entry.</summary>
        /// <param name="animationNumber">The animation number value.</param>
        /// <param name="participant">The participant value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetEntry(
            int animationNumber,
            string participant)
        {
            if (!IsValidAnimationNumber(
                animationNumber))
            {
                return false;
            }

            if (!IsValidParticipant(
                participant))
            {
                return false;
            }

            SetEntry(
                animationNumber,
                participant);

            return true;
        }

        /// <summary>Attempts to set entry.</summary>
        /// <param name="animationInput">The animation input value.</param>
        /// <param name="participant">The participant value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TrySetEntry(
            string animationInput,
            string participant)
        {
            int number;

            if (!TryResolveAnimationNumber(
                animationInput,
                out number))
            {
                return false;
            }

            return TrySetEntry(
                number,
                participant);
        }

        /// <summary>Loads entry.</summary>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
        public void LoadEntry(AnimListEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(
                    "entry");
            }

            SetEntry(
                entry.Animation,
                entry.Participant);
        }

        /// <summary>Clears entry.</summary>
        public void ClearEntry()
        {
            _animationNumber = -1;
            _participant = String.Empty;
        }

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            ClearEntry();
            ResetCatalogue();
        }

        #endregion

        #region Animation Entry Creation

        /// <summary>Creates entry.</summary>
        /// <returns>The value of <c>entry</c>.</returns>
        public AnimListEntry CreateEntry()
        {
            ValidateEntry();

            AnimListEntry entry =
                new AnimListEntry();

            entry.Animation = _animationNumber;
            entry.Participant = _participant;

            return entry;
        }

        /// <summary>Creates entry.</summary>
        /// <param name="animationNumber">The animation number value.</param>
        /// <param name="participant">The participant value.</param>
        /// <returns>The value of <c>entry</c>.</returns>
        public AnimListEntry CreateEntry(
            int animationNumber,
            string participant)
        {
            ValidateAnimationNumber(
                animationNumber);

            ValidateParticipant(
                participant);

            AnimListEntry entry =
                new AnimListEntry();

            entry.Animation = animationNumber;
            entry.Participant = participant.Trim();

            return entry;
        }

        /// <summary>Creates entry.</summary>
        /// <param name="animationInput">The animation input value.</param>
        /// <param name="participant">The participant value.</param>
        /// <returns>The value of <c>CreateEntry( ResolveAnimationNumber( animationInput), participant)</c>.</returns>
        public AnimListEntry CreateEntry(
            string animationInput,
            string participant)
        {
            return CreateEntry(
                ResolveAnimationNumber(
                    animationInput),
                participant);
        }

        /// <summary>Attempts to create entry.</summary>
        /// <param name="entry">Receives entry when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryCreateEntry(
            out AnimListEntry entry)
        {
            entry = null;

            if (!IsValid)
            {
                return false;
            }

            entry = CreateEntry();

            return true;
        }

        /// <summary>Attempts to create entry.</summary>
        /// <param name="animationInput">The animation input value.</param>
        /// <param name="participant">The participant value.</param>
        /// <param name="entry">Receives entry when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryCreateEntry(
            string animationInput,
            string participant,
            out AnimListEntry entry)
        {
            entry = null;

            int number;

            if (!TryResolveAnimationNumber(
                animationInput,
                out number))
            {
                return false;
            }

            if (!IsValidParticipant(participant))
            {
                return false;
            }

            entry = CreateEntry(
                number,
                participant);

            return true;
        }

        /// <summary>Applies to entry.</summary>
        /// <param name="entry">The entry value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: entry.</exception>
        public void ApplyToEntry(AnimListEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(
                    "entry");
            }

            ValidateEntry();

            entry.Animation = _animationNumber;
            entry.Participant = _participant;
        }

        #endregion

        #region Validation

        /// <summary>Evaluates the IsValidAnimationNumber predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="number">The number value.</param>
        /// <returns>The value of <c>number &gt;= 0</c>.</returns>
        public static bool IsValidAnimationNumber(
            int number)
        {
            return number >= 0;
        }

        /// <summary>Evaluates the IsValidParticipant predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="participant">The participant value.</param>
        /// <returns>The value of <c>!String.IsNullOrWhiteSpace( participant)</c>.</returns>
        public static bool IsValidParticipant(
            string participant)
        {
            return !String.IsNullOrWhiteSpace(
                participant);
        }

        /// <summary>Validates animation number.</summary>
        /// <param name="number">The number value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: number.</exception>
        public static void ValidateAnimationNumber(
            int number)
        {
            if (!IsValidAnimationNumber(number))
            {
                throw new ArgumentOutOfRangeException(
                    "number",
                    "The animation number cannot be negative.");
            }
        }

        /// <summary>Validates participant.</summary>
        /// <param name="participant">The participant value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A participant name is required..</exception>
        public static void ValidateParticipant(
            string participant)
        {
            if (!IsValidParticipant(participant))
            {
                throw new ArgumentException(
                    "A participant name is required.",
                    "participant");
            }
        }

        /// <summary>Validates entry.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: An animation has not been selected.; A participant name is required..</exception>
        public void ValidateEntry()
        {
            if (!HasAnimation)
            {
                throw new InvalidOperationException(
                    "An animation has not been selected.");
            }

            if (!HasParticipant)
            {
                throw new InvalidOperationException(
                    "A participant name is required.");
            }
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (!HasAnimation)
            {
                errors.Add(
                    "Enter an animation number or " +
                    "select an animation from the catalogue.");
            }

            if (!HasParticipant)
            {
                errors.Add(
                    "Enter a participant name.");
            }

            return errors.ToArray();
        }

        #endregion

        #region Information

        /// <summary>Gets entry description.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetEntryDescription()
        {
            if (!IsValid)
            {
                return "Incomplete animation entry";
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "{0}: {1} [{2}]",
                _participant,
                AnimationName,
                _animationNumber);
        }

        /// <summary>Gets status text.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetStatusText()
        {
            return String.Format(
                CultureInfo.InvariantCulture,
                "Animations: {0} | " +
                "Selected: {1} | " +
                "Participant: {2} | " +
                "Valid: {3}",
                AnimationCount,
                HasAnimation
                    ? AnimationName
                    : "None",
                HasParticipant
                    ? _participant
                    : "None",
                IsValid);
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetEntryDescription()</c>.</returns>
        public override string ToString()
        {
            return GetEntryDescription();
        }

        #endregion

        #region Cloning

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public clsDialogueAnimationEditor Clone()
        {
            clsDialogueAnimationEditor result =
                new clsDialogueAnimationEditor();

            result.ClearCatalogue();

            foreach (DialogueAnimationDefinition animation
                in _animations)
            {
                result.AddAnimation(animation);
            }

            result._animationNumber =
                _animationNumber;

            result._participant =
                _participant;

            return result;
        }

        #endregion
    }
}