// Odyssey SDK: ModItem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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

        /// <summary>Stores the item type creature.</summary>
        public const int ItemTypeCreature = 2027;

        /// <summary>Stores the item type placeable.</summary>
        public const int ItemTypePlaceable = 2044;

        /// <summary>Stores the item type door.</summary>
        public const int ItemTypeDoor = 2042;

        /// <summary>Stores the item type sound.</summary>
        public const int ItemTypeSound = 2035;

        /// <summary>Stores the item type waypoint.</summary>
        public const int ItemTypeWaypoint = 2058;

        /// <summary>Stores the item type camera.</summary>
        public const int ItemTypeCamera = 6;

        /// <summary>Stores the item type store.</summary>
        public const int ItemTypeStore = 2051;

        /// <summary>Stores the item type trigger.</summary>
        public const int ItemTypeTrigger = 2032;

        /// <summary>Stores the item type encounter.</summary>
        public const int ItemTypeEncounter = 2040;

        /// <summary>Stores the item type encounter spawn point.</summary>
        public const int ItemTypeEncounterSpawnPoint = 12040;

        /// <summary>Stores the item type item.</summary>
        public const int ItemTypeItem = 2025;

        /// <summary>Stores the item type start point.</summary>
        public const int ItemTypeStartPoint = 5000;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>ModItem</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>ModItem</c>.</summary>
        /// <param name="ScreenX">The screen x value.</param>
        /// <param name="ScreenY">The screen y value.</param>
        /// <param name="X">The x value.</param>
        /// <param name="Y">The y value.</param>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="path">The file-system path used by this operation.</param>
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

        /// <summary>Initializes a new instance of <c>ModItem</c>.</summary>
        /// <param name="ScreenX">The screen x value.</param>
        /// <param name="ScreenY">The screen y value.</param>
        /// <param name="X">The x value.</param>
        /// <param name="Y">The y value.</param>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="parent">The parent value.</param>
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
        /// <param name="ScreenX">The screen x value.</param>
        /// <param name="ScreenY">The screen y value.</param>
        /// <param name="X">The x value.</param>
        /// <param name="Y">The y value.</param>
        /// <param name="ResRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="dummy">The dummy value.</param>
        /// <param name="Tag">The tag value.</param>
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
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="itemType">The item type value.</param>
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

        /// <summary>Gets or sets the screen x.</summary>
        public int ScreenX { get; set; }

        /// <summary>Gets or sets the screen y.</summary>
        public int ScreenY { get; set; }

        #endregion

        #region World Coordinates

        /// <summary>Gets or sets the x.</summary>
        public float X { get; set; }

        /// <summary>Gets or sets the y.</summary>
        public float Y { get; set; }

        /// <summary>Gets or sets the z.</summary>
        public float Z { get; set; }

        #endregion

        #region Resource Properties

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef { get; set; }

        /// <summary>Gets or sets the path.</summary>
        public string Path { get; set; }

        /// <summary>Gets or sets the tag.</summary>
        public string Tag { get; set; }

        /// <summary>Gets or sets the item type.</summary>
        public int ItemType { get; set; }

        /// <summary>Gets or sets the parent.</summary>
        public ModItem Parent { get; set; }

        /// <summary>Gets whether this object has parent.</summary>
        public bool HasParent
        {
            get { return this.Parent != null; }
        }

        #endregion

        #region GFF Position Accessors

        /// <summary>Gets or sets the x pos accessor.</summary>
        public string XPosAccessor { get; set; }

        /// <summary>Gets or sets the y pos accessor.</summary>
        public string YPosAccessor { get; set; }

        /// <summary>Gets or sets the z pos accessor.</summary>
        public string ZPosAccessor { get; set; }

        /// <summary>Gets the x pos path.</summary>
        public string XPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.XPosAccessor);
            }
        }

        /// <summary>Gets the y pos path.</summary>
        public string YPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.YPosAccessor);
            }
        }

        /// <summary>Gets the z pos path.</summary>
        public string ZPosPath
        {
            get
            {
                return CombineNodePath(
                    this.Path,
                    this.ZPosAccessor);
            }
        }

        /// <summary>Combines node path.</summary>
        /// <param name="path">The file-system path used by this operation.</param>
        /// <param name="accessor">The accessor value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets or sets the geometry list.</summary>
        public ArrayList GeometryList { get; set; }

        /// <summary>Gets or sets the spawn point list.</summary>
        public ArrayList SpawnPointList { get; set; }

        /// <summary>Gets the geometry count.</summary>
        public int GeometryCount
        {
            get
            {
                return this.GeometryList == null
                    ? 0
                    : this.GeometryList.Count;
            }
        }

        /// <summary>Gets the spawn point count.</summary>
        public int SpawnPointCount
        {
            get
            {
                return this.SpawnPointList == null
                    ? 0
                    : this.SpawnPointList.Count;
            }
        }

        /// <summary>Gets whether this object has geometry.</summary>
        public bool HasGeometry
        {
            get { return this.GeometryCount > 0; }
        }

        /// <summary>Gets whether this object has spawn points.</summary>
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

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                return (this.ResRef ?? string.Empty) +
                    (this.FileExtension ?? string.Empty);
            }
        }

        /// <summary>Gets whether this object has resource template.</summary>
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

        /// <summary>Gets the item type name.</summary>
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
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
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
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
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

        /// <summary>Sets screen position.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        public void SetScreenPosition(
            int x,
            int y)
        {
            this.ScreenX = x;
            this.ScreenY = y;
        }

        /// <summary>Validates coordinate.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: Coordinates must be finite..</exception>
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
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>Math.Sqrt( (dx * dx) + (dy * dy))</c>.</returns>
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
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>Math.Sqrt( (dx * dx) + (dy * dy) + (dz * dz))</c>.</returns>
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
        /// <param name="item">The item value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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
        /// <param name="item">The item value.</param>
        /// <returns>The value of <c>this.IsEqual(item) &amp;&amp; item.Z == this.Z</c>.</returns>
        public bool IsEqual3D(ModItem item)
        {
            return this.IsEqual(item) &&
                item.Z == this.Z;
        }

        /// <summary>
        /// Determines whether two objects reference
        /// the same resource template.
        /// </summary>
        /// <param name="item">The item value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Compares to.</summary>
        /// <param name="item">The item value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Compares to.</summary>
        /// <param name="obj">The obj value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: Object must be a ModItem..</exception>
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
        /// <returns>The value of <c>item</c>.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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