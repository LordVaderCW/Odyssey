using System;
using System.Globalization;

namespace Odyssey.Classes.Systems.Editor.Dialogue
{
    [Serializable]
    public sealed class DialogueAnimationDefinition :
        IEquatable<DialogueAnimationDefinition>
    {
        private readonly string _name;
        private readonly int _number;

        #region Constructors

        public DialogueAnimationDefinition(
            string name,
            int number)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "An animation name is required.",
                    "name");
            }

            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "number");
            }

            _name = name.Trim();
            _number = number;
        }

        #endregion

        #region Properties

        public string Name
        {
            get { return _name; }
        }

        public int Number
        {
            get { return _number; }
        }

        public string DisplayName
        {
            get
            {
                return String.Format(
                    CultureInfo.InvariantCulture,
                    "{0} ({1})",
                    _name,
                    _number);
            }
        }

        #endregion

        #region Comparison

        public bool Equals(
            DialogueAnimationDefinition other)
        {
            return other != null &&
                _number == other._number &&
                String.Equals(
                    _name,
                    other._name,
                    StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object obj)
        {
            return Equals(
                obj as DialogueAnimationDefinition);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (_number * 397) ^
                    StringComparer.OrdinalIgnoreCase
                        .GetHashCode(_name);
            }
        }

        #endregion

        #region String Representation

        public override string ToString()
        {
            return _name;
        }

        #endregion
    }
}