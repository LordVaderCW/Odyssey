using System;
using System.Collections;

namespace Odyssey.Classes.Systems.ItemSystem.Module
{
    /// <summary>
    /// Represents an object or object instance within
    /// an Odyssey Engine module.
    /// </summary>
    [Serializable]
    public class ModItem :
        IComparable,
        IComparable<ModItem>
    {
        #region Resource Type Constants

        public const int ItemTypeCreature = 2027;

        public const int ItemTypePlaceable = 2044;

        public const int ItemTypeDoor = 2042;

        public const int ItemTypeSound = 2035;

        public const int ItemTypeWaypoint = 2058;

        public const int ItemTypeCamera = 6;

        public const int ItemTypeStore = 2051;

        public const int ItemTypeTrigger = 2032;

        public const int ItemTypeEncounter = 2040;

        public const int ItemTypeEncounterSpawnPoint = 12040;

        public const int ItemTypeItem = 2025;

        public const int ItemTypeStartPoint = 5000;

        #endregion

        #region Constructors

        public ModItem()
            : this(
                0,
                0,
                0.0F,
                0.0F,
                string.Empty,
                string.Empty)
        {
        }

        public ModItem(
            int ScreenX,
            int ScreenY,
            float X,
            float Y,
            string ResRef,
            string path)
        {
            this.ScreenX = ScreenX;
            this.ScreenY = ScreenY;

            this.X = X;
            this.Y = Y;
            this.Z = 0.0F;

            this.ResRef = ResRef ?? string.Empty;
            this.Path = path ?? string.Empty;

            this.Tag = string.Empty;

            this.XPosAccessor = string.Empty;
            this.YPosAccessor = string.Empty;
            this.ZPosAccessor = string.Empty;

            this.GeometryList = new ArrayList();
            this.SpawnPointList = new ArrayList();
        }

        public ModItem(
            int ScreenX,
            int ScreenY,
            float X,
            float Y,
            string ResRef,
            string path,
            ModItem parent)
            : this(
                ScreenX,
                ScreenY,
                X,
                Y,
                ResRef,
                path)
        {
            this.Parent = parent;
        }

        /// <summary>
        /// Retains the original constructor signature.
        /// The dummy argument has no functional purpose.
        /// </summary>
        public ModItem(
            int ScreenX,
            int ScreenY,
            float X,
            float Y,
            string ResRef,
            string path,
            bool dummy,
            string Tag)
            : this(
                ScreenX,
                ScreenY,
                X,
                Y,
                ResRef,
                path)
        {
            this.Tag = Tag ?? string.Empty;
        }

        /// <summary>
        /// Creates a module object using world coordinates.
        /// </summary>
        public ModItem(
            float x,
            float y,
            float z,
            string resRef,
            string path,
            int itemType)
            : this(
                0,
                0,
                x,
                y,
                resRef,
                path)
        {
            this.Z = z;
            this.ItemType = itemType;
        }

        #endregion

        #region Screen Coordinates

        public int ScreenX { get; set; }

        public int ScreenY { get; set; }

        #endregion

        #region World Coordinates

        public float X { get; set; }

        public float Y { get; set; }

        public float Z { get; set; }

        #endregion

        #region Resource Properties

        public string ResRef { get; set; }

        public string Path { get; set; }

        public string Tag { get; set; }

        public int ItemType { get; set; }

        public ModItem Parent { get; set; }

        public bool HasParent
        {
            get { return this.Parent != null; }
        }

        #endregion

        #region GFF Position Accessors

        public string XPosAccessor { get; set; }

        public string YPosAccessor { get; set; }

        public string ZPosAccessor { get; set; }

        public string XPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.XPosAccessor);
            }
        }

        public string YPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.YPosAccessor);
            }
        }

        public string ZPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.ZPosAccessor);
            }
        }

        private static string CombineNodePath(
            string path,
            string accessor)
        {
            if (string.IsNullOrEmpty(path))
            {
                return accessor ?? string.Empty;
            }

            if (string.IsNullOrEmpty(accessor))
            {
                return path;
            }

            return path.TrimEnd('.') +
                "." +
                accessor.TrimStart('.');
        }

        #endregion

        #region Geometry and Spawn Points

        public ArrayList GeometryList { get; set; }

        public ArrayList SpawnPointList { get; set; }

        public int GeometryCount
        {
            get
            {
                return this.GeometryList == null
                    ? 0
                    : this.GeometryList.Count;
            }
        }

        public int SpawnPointCount
        {
            get
            {
                return this.SpawnPointList == null
                    ? 0
                    : this.SpawnPointList.Count;
            }
        }

        public bool HasGeometry
        {
            get { return this.GeometryCount > 0; }
        }

        public bool HasSpawnPoints
        {
            get { return this.SpawnPointCount > 0; }
        }

        #endregion

        #region Resource Identification

        /// <summary>
        /// Returns the template extension associated
        /// with this module object type.
        /// </summary>
        public string FileExtension
        {
            get
            {
                switch (this.ItemType)
                {
                    case ItemTypeItem:
                        return ".uti";

                    case ItemTypeCreature:
                        return ".utc";

                    case ItemTypeTrigger:
                        return ".utt";

                    case ItemTypeSound:
                        return ".uts";

                    case ItemTypeEncounter:
                        return ".ute";

                    case ItemTypeDoor:
                        return ".utd";

                    case ItemTypePlaceable:
                        return ".utp";

                    case ItemTypeStore:
                        return ".utm";

                    case ItemTypeWaypoint:
                        return ".utw";

                    default:
                        return null;
                }
            }
        }

        public string FileName
        {
            get
            {
                return (this.ResRef ?? string.Empty) +
                    (this.FileExtension ?? string.Empty);
            }
        }

        public bool HasResourceTemplate
        {
            get
            {
                return
                    !string.IsNullOrEmpty(
                        this.FileExtension) &&

                    !string.IsNullOrWhiteSpace(
                        this.ResRef);
            }
        }

        public string ItemTypeName
        {
            get
            {
                switch (this.ItemType)
                {
                    case ItemTypeItem:
                        return "Item";

                    case ItemTypeCreature:
                        return "Creature";

                    case ItemTypePlaceable:
                        return "Placeable";

                    case ItemTypeDoor:
                        return "Door";

                    case ItemTypeSound:
                        return "Sound";

                    case ItemTypeWaypoint:
                        return "Waypoint";

                    case ItemTypeCamera:
                        return "Camera";

                    case ItemTypeStore:
                        return "Store";

                    case ItemTypeTrigger:
                        return "Trigger";

                    case ItemTypeEncounter:
                        return "Encounter";

                    case ItemTypeEncounterSpawnPoint:
                        return "Encounter Spawn Point";

                    case ItemTypeStartPoint:
                        return "Start Point";

                    default:
                        return "Unknown";
                }
            }
        }

        #endregion

        #region Position Management

        /// <summary>
        /// Sets the absolute world position.
        /// </summary>
        public void SetPosition(
            float x,
            float y,
            float z)
        {
            ValidateCoordinate(x, "x");
            ValidateCoordinate(y, "y");
            ValidateCoordinate(z, "z");

            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        /// <summary>
        /// Translates the object relative to its current
        /// world position.
        /// </summary>
        public void Translate(
            float x,
            float y,
            float z)
        {
            this.SetPosition(
                this.X + x,
                this.Y + y,
                this.Z + z);
        }

        public void SetScreenPosition(
            int x,
            int y)
        {
            this.ScreenX = x;
            this.ScreenY = y;
        }

        private static void ValidateCoordinate(
            float value,
            string parameterName)
        {
            if (float.IsNaN(value) ||
                float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "Coordinates must be finite.");
            }
        }

        #endregion

        #region Distance Calculations

        /// <summary>
        /// Calculates the planar distance between two objects.
        /// </summary>
        public double Distance2D(ModItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            double dx = (double)this.X - item.X;
            double dy = (double)this.Y - item.Y;

            return Math.Sqrt(
                (dx * dx) +
                (dy * dy));
        }

        /// <summary>
        /// Calculates the three-dimensional distance
        /// between two objects.
        /// </summary>
        public double Distance3D(ModItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            double dx = (double)this.X - item.X;
            double dy = (double)this.Y - item.Y;
            double dz = (double)this.Z - item.Z;

            return Math.Sqrt(
                (dx * dx) +
                (dy * dy) +
                (dz * dz));
        }

        #endregion

        #region Object Comparison

        /// <summary>
        /// Preserves the original two-dimensional
        /// module item comparison.
        /// </summary>
        public bool IsEqual(ModItem item)
        {
            return
                item != null &&
                item.ItemType == this.ItemType &&
                item.X == this.X &&
                item.Y == this.Y &&

                string.Equals(
                    item.ResRef ?? string.Empty,
                    this.ResRef ?? string.Empty,
                    StringComparison.Ordinal);
        }

        /// <summary>
        /// Compares resource identity and all three
        /// world coordinates.
        /// </summary>
        public bool IsEqual3D(ModItem item)
        {
            return this.IsEqual(item) &&
                item.Z == this.Z;
        }

        /// <summary>
        /// Determines whether two objects reference
        /// the same resource template.
        /// </summary>
        public bool IsSameResource(ModItem item)
        {
            return
                item != null &&
                this.HasResourceTemplate &&
                item.HasResourceTemplate &&
                item.ItemType == this.ItemType &&

                string.Equals(
                    item.ResRef,
                    this.ResRef,
                    StringComparison.OrdinalIgnoreCase);
        }

        public int CompareTo(ModItem item)
        {
            if (item == null)
            {
                return 1;
            }

            return string.Compare(
                this.ResRef,
                item.ResRef,
                StringComparison.OrdinalIgnoreCase);
        }

        public int CompareTo(object obj)
        {
            if (obj == null)
            {
                return 1;
            }

            ModItem item = obj as ModItem;

            if (item == null)
            {
                throw new ArgumentException(
                    "Object must be a ModItem.",
                    "obj");
            }

            return this.CompareTo(item);
        }

        #endregion

        #region Cloning

        /// <summary>
        /// Creates a copy of this module object.
        /// Geometry and spawn-point collections are copied,
        /// but their individual elements remain shared.
        /// </summary>
        public ModItem Clone()
        {
            ModItem item = new ModItem(
                this.ScreenX,
                this.ScreenY,
                this.X,
                this.Y,
                this.ResRef,
                this.Path);

            item.Z = this.Z;

            item.Tag = this.Tag;

            item.ItemType = this.ItemType;

            item.XPosAccessor = this.XPosAccessor;
            item.YPosAccessor = this.YPosAccessor;
            item.ZPosAccessor = this.ZPosAccessor;

            item.Parent = this.Parent;

            item.GeometryList =
                this.GeometryList == null
                    ? new ArrayList()
                    : (ArrayList)this.GeometryList.Clone();

            item.SpawnPointList =
                this.SpawnPointList == null
                    ? new ArrayList()
                    : (ArrayList)this.SpawnPointList.Clone();

            return item;
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return string.Format(
                "{0}: {1} ({2}, {3}, {4})",
                this.ItemTypeName,
                this.ResRef,
                this.X,
                this.Y,
                this.Z);
        }

        #endregion
    }
}