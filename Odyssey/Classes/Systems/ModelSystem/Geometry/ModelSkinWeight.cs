using System;

namespace Odyssey.Classes.Systems.ModelSystem.Geometry
{
    public sealed class ModelSkinWeight
    {
        public string BoneName { get; private set; }
        public double Weight { get; private set; }

        public ModelSkinWeight(string boneName, double weight)
        {
            if (string.IsNullOrWhiteSpace(boneName))
                throw new ArgumentException(
                    "A bone name is required.", "boneName");

            if (double.IsNaN(weight) ||
                double.IsInfinity(weight) ||
                weight < 0.0)
            {
                throw new ArgumentOutOfRangeException("weight");
            }

            BoneName = boneName.Trim();
            Weight = weight;
        }

        public ModelSkinWeight Clone()
        {
            return new ModelSkinWeight(BoneName, Weight);
        }
    }
}