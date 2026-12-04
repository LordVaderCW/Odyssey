using System;

namespace Odyssey.Classes.Systems.Dialogue
{
    [Serializable]
    public sealed class DialogueStuntEntry
    {
        private string _participant;
        private string _stuntModel;

        public string Participant
        {
            get { return _participant; }
            set { _participant = value ?? string.Empty; }
        }

        public string StuntModel
        {
            get { return _stuntModel; }

            set
            {
                string model = value == null
                    ? string.Empty
                    : value.Trim();

                if (model.Length > 16)
                {
                    throw new ArgumentException(
                        "Stunt model ResRef cannot exceed 16 characters.",
                        "value");
                }

                _stuntModel = model;
            }
        }

        public bool HasParticipant
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Participant);
            }
        }

        public bool HasStuntModel
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    StuntModel);
            }
        }

        public bool IsValid
        {
            get
            {
                return HasParticipant &&
                       HasStuntModel;
            }
        }

        public DialogueStuntEntry()
            : this(string.Empty, string.Empty)
        {
        }

        public DialogueStuntEntry(
            string participant,
            string stuntModel)
        {
            Participant = participant;
            StuntModel = stuntModel;
        }

        public DialogueStuntEntry Clone()
        {
            return new DialogueStuntEntry(
                Participant,
                StuntModel);
        }

        public override string ToString()
        {
            return Participant + " - " + StuntModel;
        }
    }
}