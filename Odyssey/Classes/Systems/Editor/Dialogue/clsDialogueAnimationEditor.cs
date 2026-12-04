using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

using Odyssey.Classes.Global.Shared;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    public sealed class clsDialogueAnimationEditor
    {
        private static readonly
            ReadOnlyCollection<DialogueAnimationDefinition>
            _defaultAnimations = BuildDefaultCatalogue();

        private readonly List<DialogueAnimationDefinition>
            _animations;

        private readonly Dictionary<int, DialogueAnimationDefinition>
            _animationsByNumber;

        private readonly Dictionary<string, DialogueAnimationDefinition>
            _animationsByName;

        private int _animationNumber = -1;

        private string _participant = String.Empty;

        #region Constructors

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

        public clsDialogueAnimationEditor(
            int animationNumber,
            string participant)
            : this()
        {
            SetEntry(animationNumber, participant);
        }

        public clsDialogueAnimationEditor(
            string animationName,
            string participant)
            : this()
        {
            SetEntry(animationName, participant);
        }

        #endregion

        #region Properties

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

        public DialogueAnimationDefinition SelectedAnimation
        {
            get
            {
                return GetAnimation(_animationNumber);
            }
        }

        public bool HasAnimation
        {
            get
            {
                return IsValidAnimationNumber(
                    _animationNumber);
            }
        }

        public bool HasParticipant
        {
            get
            {
                return IsValidParticipant(
                    _participant);
            }
        }

        public bool IsValid
        {
            get
            {
                return HasAnimation &&
                    HasParticipant;
            }
        }

        public bool IsKnownAnimation
        {
            get
            {
                return ContainsAnimation(
                    _animationNumber);
            }
        }

        public bool IsCustomAnimation
        {
            get
            {
                return HasAnimation &&
                    !IsKnownAnimation;
            }
        }

        public int AnimationCount
        {
            get
            {
                return _animations.Count;
            }
        }

        public int DefaultAnimationCount
        {
            get
            {
                return _defaultAnimations.Count;
            }
        }

        public bool HasAnimations
        {
            get
            {
                return _animations.Count > 0;
            }
        }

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

        public static IList<DialogueAnimationDefinition>
            GetDefaultAnimations()
        {
            return _defaultAnimations;
        }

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

        public void AddAnimation(
            string name,
            int number)
        {
            AddAnimation(
                new DialogueAnimationDefinition(
                    name,
                    number));
        }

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

        public void ClearCatalogue()
        {
            _animations.Clear();
            _animationsByNumber.Clear();
            _animationsByName.Clear();
        }

        public bool ContainsAnimation(int number)
        {
            return _animationsByNumber.ContainsKey(
                number);
        }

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

        public bool TryGetAnimation(
            int number,
            out DialogueAnimationDefinition animation)
        {
            return _animationsByNumber.TryGetValue(
                number,
                out animation);
        }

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

        public int GetAnimationIndex(int number)
        {
            DialogueAnimationDefinition animation =
                GetAnimation(number);

            return animation == null
                ? -1
                : _animations.IndexOf(animation);
        }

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

        public void SelectAnimation(int number)
        {
            AnimationNumber = number;
        }

        public void SelectAnimation(string name)
        {
            AnimationNumber =
                GetAnimationNumber(name);
        }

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

        public void SelectAnimationAt(int index)
        {
            SelectAnimation(
                GetAnimationAt(index));
        }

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

        public bool TrySelectAnimation(int number)
        {
            if (!IsValidAnimationNumber(number))
            {
                return false;
            }

            AnimationNumber = number;

            return true;
        }

        public void ClearAnimationSelection()
        {
            _animationNumber = -1;
        }

        #endregion

        #region Animation Input Parsing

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

        public void SetParticipant(string participant)
        {
            ValidateParticipant(participant);

            _participant = participant.Trim();
        }

        public bool TrySetParticipant(string participant)
        {
            if (!IsValidParticipant(participant))
            {
                return false;
            }

            _participant = participant.Trim();

            return true;
        }

        public void ClearParticipant()
        {
            _participant = String.Empty;
        }

        #endregion

        #region Entry Management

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

        public void SetEntry(
            string animationInput,
            string participant)
        {
            int number =
                ResolveAnimationNumber(
                    animationInput);

            SetEntry(number, participant);
        }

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

        public void ClearEntry()
        {
            _animationNumber = -1;
            _participant = String.Empty;
        }

        public void Reset()
        {
            ClearEntry();
            ResetCatalogue();
        }

        #endregion

        #region Animation Entry Creation

        public AnimListEntry CreateEntry()
        {
            ValidateEntry();

            AnimListEntry entry =
                new AnimListEntry();

            entry.Animation = _animationNumber;
            entry.Participant = _participant;

            return entry;
        }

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

        public AnimListEntry CreateEntry(
            string animationInput,
            string participant)
        {
            return CreateEntry(
                ResolveAnimationNumber(
                    animationInput),
                participant);
        }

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

        public static bool IsValidAnimationNumber(
            int number)
        {
            return number >= 0;
        }

        public static bool IsValidParticipant(
            string participant)
        {
            return !String.IsNullOrWhiteSpace(
                participant);
        }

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

        public override string ToString()
        {
            return GetEntryDescription();
        }

        #endregion

        #region Cloning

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