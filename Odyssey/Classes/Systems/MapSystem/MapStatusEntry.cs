using System;

namespace Odyssey.Classes.Systems.MapSystem
{
    public sealed class MapStatusEntry
    {
        public string MapName { get; set; }

        public string ModuleName { get; set; }

        public string MapAssembler { get; set; }

        public string MapCalibrator { get; set; }

        public string SmallMapPath { get; set; }

        public string LargeMapPath { get; set; }

        public MapAvailability SmallMapStatus { get; set; }

        public MapAvailability LargeMapStatus { get; set; }

        public MapStatusEntry()
        {
            MapName = String.Empty;
            ModuleName = String.Empty;
            MapAssembler = String.Empty;
            MapCalibrator = String.Empty;

            SmallMapPath = String.Empty;
            LargeMapPath = String.Empty;

            SmallMapStatus = MapAvailability.Unsupported;
            LargeMapStatus = MapAvailability.Unsupported;
        }

        public bool HasSmallMap
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.Available;
            }
        }

        public bool HasLargeMap
        {
            get
            {
                return LargeMapStatus ==
                    MapAvailability.Available;
            }
        }

        public bool HasAnyMap
        {
            get { return HasSmallMap || HasLargeMap; }
        }

        public bool HasMissingFiles
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.FileMissing ||
                    LargeMapStatus ==
                    MapAvailability.FileMissing;
            }
        }

        public bool IsUnsupported
        {
            get
            {
                return SmallMapStatus ==
                    MapAvailability.Unsupported &&
                    LargeMapStatus ==
                    MapAvailability.Unsupported;
            }
        }

        public static string GetStatusText(
            MapAvailability availability)
        {
            switch (availability)
            {
                case MapAvailability.Available:
                    return "Available";

                case MapAvailability.FileMissing:
                    return "File Missing";

                case MapAvailability.Unsupported:
                    return "Unsupported";

                default:
                    throw new ArgumentOutOfRangeException(
                        "availability");
            }
        }

        public string SmallMapStatusText
        {
            get
            {
                return GetStatusText(SmallMapStatus);
            }
        }

        public string LargeMapStatusText
        {
            get
            {
                return GetStatusText(LargeMapStatus);
            }
        }

        public MapStatusEntry Clone()
        {
            return (MapStatusEntry)MemberwiseClone();
        }

        public override string ToString()
        {
            return String.Format(
                "{0}: Small = {1}, Large = {2}",
                MapName,
                SmallMapStatusText,
                LargeMapStatusText);
        }
    }
}