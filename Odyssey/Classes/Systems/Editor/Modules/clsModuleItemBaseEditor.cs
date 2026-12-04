// Odyssey SDK: clsModuleItemBaseEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    /// <summary>Provides module item base editor functionality in the Odyssey.Classes.Systems.Editor.Modules namespace.</summary>
    public class clsModuleItemBaseEditor
    {
        #region Fields

        /// <summary>Stores the item type.</summary>
        private ModuleItemType _itemType;

        /// <summary>Stores the x orientation.</summary>
        private float _xOrientation;

        /// <summary>Stores the y orientation.</summary>
        private float _yOrientation;

        /// <summary>Stores the xy angle.</summary>
        private double _xyAngle;

        /// <summary>Stores the spawn point bearing.</summary>
        private float _spawnPointBearing;

        /// <summary>Stores the spawn point xy angle.</summary>
        private double _spawnPointXYAngle;

        /// <summary>Stores the camera orientation quat.</summary>
        private GFFType16 _cameraOrientationQuat;

        /// <summary>Stores the camera orientation euler angles.</summary>
        private GFFType17 _cameraOrientationEulerAngles;

        /// <summary>Stores the spawn points.</summary>
        private readonly List<GFFType16> _spawnPoints =
            new List<GFFType16>();

        /// <summary>Stores the selected spawn point index.</summary>
        private int _selectedSpawnPointIndex;

        /// <summary>Stores the linked to fields enabled.</summary>
        private bool _linkedToFieldsEnabled;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsModuleItemBaseEditor</c>.</summary>
        public clsModuleItemBaseEditor()
        {
            Reset();
        }

        /// <summary>Initializes a new instance of <c>clsModuleItemBaseEditor</c>.</summary>
        /// <param name="itemType">The item type value.</param>
        public clsModuleItemBaseEditor(
            int itemType)
            : this()
        {
            SetupForItemType(itemType);
        }

        /// <summary>Initializes a new instance of <c>clsModuleItemBaseEditor</c>.</summary>
        /// <param name="itemType">The item type value.</param>
        public clsModuleItemBaseEditor(
            ModuleItemType itemType)
            : this()
        {
            SetupForItemType(itemType);
        }

        #endregion

        #region General Properties

        /// <summary>Gets or sets the item type.</summary>
        public ModuleItemType ItemType
        {
            get
            {
                return this._itemType;
            }
            set
            {
                SetupForItemType(value);
            }
        }

        /// <summary>Gets or sets the item type id.</summary>
        public int ItemTypeID
        {
            get
            {
                return (int)this.ItemType;
            }
            set
            {
                SetupForItemType(value);
            }
        }

        /// <summary>Gets or sets the res ref.</summary>
        public string ResRef { get; set; }

        /// <summary>Gets or sets the tag.</summary>
        public string Tag { get; set; }

        /// <summary>Gets or sets the localized name.</summary>
        public string LocalizedName { get; set; }

        /// <summary>Gets or sets the name lang.</summary>
        public int NameLang { get; set; }

        /// <summary>Gets or sets the x position.</summary>
        public float XPosition { get; set; }

        /// <summary>Gets or sets the y position.</summary>
        public float YPosition { get; set; }

        /// <summary>Gets or sets the z position.</summary>
        public float ZPosition { get; set; }

        /// <summary>Gets the item type name.</summary>
        public string ItemTypeName
        {
            get
            {
                return GetItemTypeName(this.ItemType);
            }
        }

        /// <summary>Gets the editor title.</summary>
        public string EditorTitle
        {
            get
            {
                return this.ItemTypeName +
                    " Properties";
            }
        }

        /// <summary>Gets whether this object has res ref.</summary>
        public bool HasResRef
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ResRef);
            }
        }

        /// <summary>Gets whether this object has tag.</summary>
        public bool HasTag
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.Tag);
            }
        }

        #endregion

        #region Resource Type Properties

        /// <summary>Gets whether the camera condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCamera
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Camera;
            }
        }

        /// <summary>Gets whether the creature condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsCreature
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Creature;
            }
        }

        /// <summary>Gets whether the door condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDoor
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Door;
            }
        }

        /// <summary>Gets whether the trigger condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsTrigger
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Trigger;
            }
        }

        /// <summary>Gets whether the placeable condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPlaceable
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Placeable;
            }
        }

        /// <summary>Gets whether the sound condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsSound
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Sound;
            }
        }

        /// <summary>Gets whether the merchant condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsMerchant
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Merchant;
            }
        }

        /// <summary>Gets whether the waypoint condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsWaypoint
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Waypoint;
            }
        }

        /// <summary>Gets whether the encounter condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEncounter
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Encounter;
            }
        }

        /// <summary>Gets the supports orientation.</summary>
        public bool SupportsOrientation
        {
            get
            {
                return this.IsCreature ||
                    this.IsDoor ||
                    this.IsPlaceable ||
                    this.IsMerchant ||
                    this.IsWaypoint;
            }
        }

        /// <summary>Gets the uses orientation vector.</summary>
        public bool UsesOrientationVector
        {
            get
            {
                return this.IsCreature ||
                    this.IsMerchant ||
                    this.IsWaypoint;
            }
        }

        /// <summary>Gets the uses scalar bearing.</summary>
        public bool UsesScalarBearing
        {
            get
            {
                return this.IsDoor ||
                    this.IsPlaceable;
            }
        }

        /// <summary>Gets the supports linked to.</summary>
        public bool SupportsLinkedTo
        {
            get
            {
                return this.IsDoor ||
                    this.IsTrigger ||
                    this.IsWaypoint;
            }
        }

        /// <summary>Gets the supports spawn points.</summary>
        public bool SupportsSpawnPoints
        {
            get
            {
                return this.IsEncounter;
            }
        }

        /// <summary>Gets the supports camera orientation.</summary>
        public bool SupportsCameraOrientation
        {
            get
            {
                return this.IsCamera;
            }
        }

        /// <summary>Gets the supports tag editing.</summary>
        public bool SupportsTagEditing
        {
            get
            {
                return this.IsDoor ||
                    this.IsWaypoint;
            }
        }

        /// <summary>Gets the supports resource reference.</summary>
        public bool SupportsResourceReference
        {
            get
            {
                return !this.IsCamera &&
                    this.ItemType !=
                    ModuleItemType.Undefined;
            }
        }

        #endregion

        #region Position Management

        /// <summary>Gets or sets the position.</summary>
        public GFFType17 Position
        {
            get
            {
                GFFType17 position = new GFFType17();

                position.X = this.XPosition;
                position.Y = this.YPosition;
                position.Z = this.ZPosition;

                return position;
            }
            set
            {
                SetPosition(
                    value.X,
                    value.Y,
                    value.Z);
            }
        }

        /// <summary>Sets position.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void SetPosition(
            float x,
            float y,
            float z)
        {
            clsModuleOrientation.ValidateFinite(
                x,
                "x");

            clsModuleOrientation.ValidateFinite(
                y,
                "y");

            clsModuleOrientation.ValidateFinite(
                z,
                "z");

            this.XPosition = x;
            this.YPosition = y;
            this.ZPosition = z;
        }

        /// <summary>Performs the translate operation.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void Translate(
            float x,
            float y,
            float z)
        {
            SetPosition(
                this.XPosition + x,
                this.YPosition + y,
                this.ZPosition + z);
        }

        /// <summary>Resets position.</summary>
        public void ResetPosition()
        {
            SetPosition(
                0.0F,
                0.0F,
                0.0F);
        }

        #endregion

        #region Orientation Properties

        /// <summary>Gets or sets the x orientation.</summary>
        public float XOrientation
        {
            get
            {
                return this._xOrientation;
            }
            set
            {
                SetOrientation(
                    value,
                    this._yOrientation);
            }
        }

        /// <summary>Gets or sets the y orientation.</summary>
        public float YOrientation
        {
            get
            {
                return this._yOrientation;
            }
            set
            {
                SetOrientation(
                    this._xOrientation,
                    value);
            }
        }

        /// <summary>Gets or sets the xy angle.</summary>
        public float XYAngle
        {
            get
            {
                return (float)this._xyAngle;
            }
            set
            {
                SetOrientationAngle(value);
            }
        }

        /// <summary>Gets or sets the bearing.</summary>
        public float Bearing
        {
            get
            {
                return GetBearing(this.ItemType);
            }
            set
            {
                SetBearing(
                    this.ItemType,
                    value);
            }
        }

        /// <summary>Gets whether this object has unit orientation.</summary>
        public bool HasUnitOrientation
        {
            get
            {
                return clsModuleOrientation
                    .IsUnitOrientation(
                        this.XOrientation,
                        this.YOrientation);
            }
        }

        #endregion

        #region Orientation Management

        /// <summary>Performs the setup orientation indicators operation.</summary>
        public void SetupOrientationIndicators()
        {
            this._xyAngle =
                clsModuleOrientation.OrientationToAngle(
                    this._xOrientation,
                    this._yOrientation);
        }

        /// <summary>Performs the setup orientation indicators operation.</summary>
        /// <param name="xOrientation">The x orientation value.</param>
        /// <param name="yOrientation">The y orientation value.</param>
        public void SetupOrientationIndicators(
            float xOrientation,
            float yOrientation)
        {
            SetOrientation(
                xOrientation,
                yOrientation);
        }

        /// <summary>Sets orientation.</summary>
        /// <param name="xOrientation">The x orientation value.</param>
        /// <param name="yOrientation">The y orientation value.</param>
        public void SetOrientation(
            float xOrientation,
            float yOrientation)
        {
            double angle =
                clsModuleOrientation.OrientationToAngle(
                    xOrientation,
                    yOrientation);

            this._xOrientation = xOrientation;

            this._yOrientation = yOrientation;

            this._xyAngle = angle;
        }

        /// <summary>Sets orientation angle.</summary>
        /// <param name="angle">The angle value.</param>
        public void SetOrientationAngle(double angle)
        {
            angle =
                clsModuleOrientation.NormaliseDegrees(
                    angle);

            float x;
            float y;

            clsModuleOrientation.AngleToOrientation(
                angle,
                out x,
                out y);

            this._xyAngle = angle;

            this._xOrientation = x;

            this._yOrientation = y;
        }

        /// <summary>Performs the rotate operation.</summary>
        /// <param name="degrees">The degrees value.</param>
        public void Rotate(double degrees)
        {
            SetOrientationAngle(
                this._xyAngle + degrees);
        }

        /// <summary>Resets orientation.</summary>
        public void ResetOrientation()
        {
            SetOrientationAngle(0.0);
        }

        /// <summary>Performs the normalise orientation operation.</summary>
        public void NormaliseOrientation()
        {
            float x = this.XOrientation;

            float y = this.YOrientation;

            clsModuleOrientation.NormaliseOrientation(
                ref x,
                ref y);

            SetOrientation(x, y);
        }

        #endregion

        #region Bearing Management

        /// <summary>Gets bearing.</summary>
        /// <param name="modItemType">The mod item type value.</param>
        /// <returns>The value of <c>GetBearing( (ModuleItemType)modItemType)</c>.</returns>
        public float GetBearing(int modItemType)
        {
            return GetBearing(
                (ModuleItemType)modItemType);
        }

        /// <summary>Gets bearing.</summary>
        /// <param name="modItemType">The mod item type value.</param>
        /// <returns>The value of <c>clsModuleOrientation.AngleToBearing( modItemType, this._xyAngle)</c>.</returns>
        public float GetBearing(
            ModuleItemType modItemType)
        {
            return clsModuleOrientation.AngleToBearing(
                modItemType,
                this._xyAngle);
        }

        /// <summary>Sets bearing.</summary>
        /// <param name="modItemType">The mod item type value.</param>
        /// <param name="bearing">The bearing value.</param>
        public void SetBearing(
            int modItemType,
            float bearing)
        {
            SetBearing(
                (ModuleItemType)modItemType,
                bearing);
        }

        /// <summary>Sets bearing.</summary>
        /// <param name="modItemType">The mod item type value.</param>
        /// <param name="bearing">The bearing value.</param>
        public void SetBearing(
            ModuleItemType modItemType,
            float bearing)
        {
            double angle =
                clsModuleOrientation.BearingToAngle(
                    modItemType,
                    bearing);

            SetOrientationAngle(angle);
        }

        #endregion

        #region Transition Properties

        /// <summary>Gets or sets the door linked to.</summary>
        public string DoorLinkedTo { get; set; }

        /// <summary>Gets or sets the door linked to flags.</summary>
        public byte DoorLinkedToFlags { get; set; }

        /// <summary>Gets or sets the door linked to module.</summary>
        public string DoorLinkedToModule { get; set; }

        /// <summary>Gets or sets the door linked to transition destin.</summary>
        public string DoorLinkedToTransitionDestin
        {
            get;
            set;
        }

        /// <summary>Gets or sets the waypoint linked to.</summary>
        public string WaypointLinkedTo { get; set; }

        /// <summary>Gets or sets the waypoint map note.</summary>
        public string WaypointMapNote { get; set; }

        /// <summary>Gets or sets the waypoint has map note.</summary>
        public bool WaypointHasMapNote { get; set; }

        /// <summary>Gets or sets the waypoint map note enabled.</summary>
        public bool WaypointMapNoteEnabled { get; set; }

        /// <summary>Gets the linked to fields enabled.</summary>
        public bool LinkedToFieldsEnabled
        {
            get
            {
                return this.SupportsLinkedTo &&
                    this._linkedToFieldsEnabled;
            }
        }

        /// <summary>Gets whether this object has linked module.</summary>
        public bool HasLinkedModule
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.DoorLinkedToModule);
            }
        }

        /// <summary>Gets whether this object has transition destination.</summary>
        public bool HasTransitionDestination
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.DoorLinkedTo);
            }
        }

        #endregion

        #region Transition Management

        /// <summary>Performs the enable linked to fields operation.</summary>
        public void EnableLinkedToFields()
        {
            this._linkedToFieldsEnabled = true;
        }

        /// <summary>Performs the disable linked to fields operation.</summary>
        public void DisableLinkedToFields()
        {
            this._linkedToFieldsEnabled = false;
        }

        /// <summary>Configures transition.</summary>
        /// <param name="linkedTo">The linked to value.</param>
        /// <param name="linkedToFlags">The linked to flags value.</param>
        /// <param name="linkedModule">The linked module value.</param>
        /// <param name="transitionDestination">The transition destination value.</param>
        /// <exception cref="InvalidOperationException">An explicit check fails: This resource does not support module transitions.; Transition editing is disabled..</exception>
        public void ConfigureTransition(
            string linkedTo,
            byte linkedToFlags,
            string linkedModule,
            string transitionDestination)
        {
            if (!this.IsDoor && !this.IsTrigger)
            {
                throw new InvalidOperationException(
                    "This resource does not support module transitions.");
            }

            if (!this.LinkedToFieldsEnabled)
            {
                throw new InvalidOperationException(
                    "Transition editing is disabled.");
            }

            this.DoorLinkedTo =
                linkedTo ?? String.Empty;

            this.DoorLinkedToFlags =
                linkedToFlags;

            this.DoorLinkedToModule =
                linkedModule ?? String.Empty;

            this.DoorLinkedToTransitionDestin =
                transitionDestination ?? String.Empty;
        }

        /// <summary>Clears transition.</summary>
        public void ClearTransition()
        {
            this.DoorLinkedTo = String.Empty;

            this.DoorLinkedToFlags = 0;

            this.DoorLinkedToModule = String.Empty;

            this.DoorLinkedToTransitionDestin =
                String.Empty;
        }

        #endregion

        #region Camera Properties

        /// <summary>Gets or sets the camera id.</summary>
        public int CameraID { get; set; }

        /// <summary>Gets or sets the camera field of view.</summary>
        public float CameraFieldOfView { get; set; }

        /// <summary>Gets or sets the camera height.</summary>
        public float CameraHeight { get; set; }

        /// <summary>Gets or sets the camera mic range.</summary>
        public float CameraMicRange { get; set; }

        /// <summary>Gets or sets the camera pitch.</summary>
        public float CameraPitch { get; set; }

        /// <summary>Gets or sets the camera orientation quat.</summary>
        public GFFType16 CameraOrientationQuat
        {
            get
            {
                return clsModuleOrientation.CopyQuaternion(
                    this._cameraOrientationQuat);
            }
            set
            {
                SetCameraQuaternion(value);
            }
        }

        /// <summary>Gets or sets the camera orientation euler angles.</summary>
        public GFFType17 CameraOrientationEulerAngles
        {
            get
            {
                return clsModuleOrientation.CopyEulerAngles(
                    this._cameraOrientationEulerAngles);
            }
            set
            {
                SetCameraEulerAngles(value);
            }
        }

        /// <summary>Gets or sets the camera orientation x.</summary>
        public float CameraOrientationX
        {
            get
            {
                return this._cameraOrientationEulerAngles.X;
            }
            set
            {
                SetCameraEulerAngles(
                    value,
                    this.CameraOrientationY,
                    this.CameraOrientationZ);
            }
        }

        /// <summary>Gets or sets the camera orientation y.</summary>
        public float CameraOrientationY
        {
            get
            {
                return this._cameraOrientationEulerAngles.Y;
            }
            set
            {
                SetCameraEulerAngles(
                    this.CameraOrientationX,
                    value,
                    this.CameraOrientationZ);
            }
        }

        /// <summary>Gets or sets the camera orientation z.</summary>
        public float CameraOrientationZ
        {
            get
            {
                return this._cameraOrientationEulerAngles.Z;
            }
            set
            {
                SetCameraEulerAngles(
                    this.CameraOrientationX,
                    this.CameraOrientationY,
                    value);
            }
        }

        #endregion

        #region Camera Management

        /// <summary>Sets camera quaternion.</summary>
        /// <param name="quaternion">The quaternion value.</param>
        public void SetCameraQuaternion(
            GFFType16 quaternion)
        {
            GFFType16 normalised =
                clsModuleOrientation.NormaliseQuaternion(
                    quaternion);

            GFFType17 angles =
                clsModuleOrientation.QuaternionToEuler(
                    normalised);

            this._cameraOrientationQuat = normalised;

            this._cameraOrientationEulerAngles = angles;
        }

        /// <summary>Sets camera euler angles.</summary>
        /// <param name="angles">The angles value.</param>
        public void SetCameraEulerAngles(
            GFFType17 angles)
        {
            GFFType16 quaternion =
                clsModuleOrientation.EulerToQuaternion(
                    angles);

            this._cameraOrientationEulerAngles =
                clsModuleOrientation.CopyEulerAngles(
                    angles);

            this._cameraOrientationQuat = quaternion;
        }

        /// <summary>Sets camera euler angles.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void SetCameraEulerAngles(
            float x,
            float y,
            float z)
        {
            SetCameraEulerAngles(
                clsModuleOrientation.CreateEulerAngles(
                    x,
                    y,
                    z));
        }

        /// <summary>Performs the rotate camera operation.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void RotateCamera(
            float x,
            float y,
            float z)
        {
            SetCameraEulerAngles(
                this.CameraOrientationX + x,
                this.CameraOrientationY + y,
                this.CameraOrientationZ + z);
        }

        /// <summary>Configures camera.</summary>
        /// <param name="cameraID">The camera id value.</param>
        /// <param name="fieldOfView">The field of view value.</param>
        /// <param name="height">The height value.</param>
        /// <param name="micRange">The mic range value.</param>
        /// <param name="pitch">The pitch value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: cameraID; fieldOfView; micRange.</exception>
        public void ConfigureCamera(
            int cameraID,
            float fieldOfView,
            float height,
            float micRange,
            float pitch)
        {
            if (cameraID < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "cameraID");
            }

            clsModuleOrientation.ValidateFinite(
                fieldOfView,
                "fieldOfView");

            clsModuleOrientation.ValidateFinite(
                height,
                "height");

            clsModuleOrientation.ValidateFinite(
                micRange,
                "micRange");

            clsModuleOrientation.ValidateFinite(
                pitch,
                "pitch");

            if (fieldOfView <= 0.0F ||
                fieldOfView >= 180.0F)
            {
                throw new ArgumentOutOfRangeException(
                    "fieldOfView");
            }

            if (micRange < 0.0F)
            {
                throw new ArgumentOutOfRangeException(
                    "micRange");
            }

            this.CameraID = cameraID;

            this.CameraFieldOfView = fieldOfView;

            this.CameraHeight = height;

            this.CameraMicRange = micRange;

            this.CameraPitch = pitch;
        }

        /// <summary>Resets camera orientation.</summary>
        public void ResetCameraOrientation()
        {
            SetCameraEulerAngles(
                0.0F,
                0.0F,
                0.0F);
        }

        /// <summary>Resets camera.</summary>
        public void ResetCamera()
        {
            ConfigureCamera(
                0,
                55.0F,
                2.0F,
                0.0F,
                0.0F);

            ResetCameraOrientation();
        }

        #endregion

        #region Spawn Point Properties

        /// <summary>Gets or sets the spawn points.</summary>
        public GFFType16[] SpawnPoints
        {
            get
            {
                return GetSpawnPoints();
            }
            set
            {
                SetSpawnPoints(value);
            }
        }

        /// <summary>Gets the spawn point count.</summary>
        public int SpawnPointCount
        {
            get
            {
                return this._spawnPoints.Count;
            }
        }

        /// <summary>Gets whether this object has spawn points.</summary>
        public bool HasSpawnPoints
        {
            get
            {
                return this.SpawnPointCount > 0;
            }
        }

        /// <summary>Gets or sets the selected spawn point index.</summary>
        public int SelectedSpawnPointIndex
        {
            get
            {
                return this._selectedSpawnPointIndex;
            }
            set
            {
                SelectSpawnPoint(value);
            }
        }

        /// <summary>Gets whether this object has selected spawn point.</summary>
        public bool HasSelectedSpawnPoint
        {
            get
            {
                return this.SelectedSpawnPointIndex >= 0 &&
                    this.SelectedSpawnPointIndex <
                    this.SpawnPointCount;
            }
        }

        /// <summary>Gets or sets the selected spawn point.</summary>
        public GFFType16 SelectedSpawnPoint
        {
            get
            {
                ValidateSelectedSpawnPoint();

                return GetSpawnPoint(
                    this.SelectedSpawnPointIndex);
            }
            set
            {
                ValidateSelectedSpawnPoint();

                SetSpawnPoint(
                    this.SelectedSpawnPointIndex,
                    value);
            }
        }

        /// <summary>Gets or sets the spawn point bearing.</summary>
        public float SpawnPointBearing
        {
            get
            {
                return this._spawnPointBearing;
            }
            set
            {
                SetSpawnPointBearing(value);
            }
        }

        /// <summary>Gets or sets the spawn point xy angle.</summary>
        public float SpawnPointXYAngle
        {
            get
            {
                return (float)this._spawnPointXYAngle;
            }
            set
            {
                SetSpawnPointAngle(value);
            }
        }

        #endregion

        #region Spawn Point Validation

        /// <summary>Validates spawn point index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateSpawnPointIndex(int index)
        {
            if (index < 0 ||
                index >= this.SpawnPointCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates selected spawn point.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No encounter spawn point is selected..</exception>
        private void ValidateSelectedSpawnPoint()
        {
            if (!this.HasSelectedSpawnPoint)
            {
                throw new InvalidOperationException(
                    "No encounter spawn point is selected.");
            }
        }

        /// <summary>Copies spawn point.</summary>
        /// <param name="point">The point value.</param>
        /// <returns>The value of <c>copy</c>.</returns>
        private static GFFType16 CopySpawnPoint(
            GFFType16 point)
        {
            clsModuleOrientation.ValidateFinite(
                point.X,
                "point.X");

            clsModuleOrientation.ValidateFinite(
                point.Y,
                "point.Y");

            clsModuleOrientation.ValidateFinite(
                point.Z,
                "point.Z");

            clsModuleOrientation.ValidateFinite(
                point.W,
                "point.W");

            GFFType16 copy = new GFFType16();

            copy.X = point.X;
            copy.Y = point.Y;
            copy.Z = point.Z;
            copy.W = point.W;

            return copy;
        }

        #endregion

        #region Spawn Point Collection

        /// <summary>Gets spawn points.</summary>
        /// <returns>The value of <c>points</c>.</returns>
        public GFFType16[] GetSpawnPoints()
        {
            GFFType16[] points =
                new GFFType16[this.SpawnPointCount];

            for (int i = 0; i < points.Length; i++)
            {
                points[i] = CopySpawnPoint(
                    this._spawnPoints[i]);
            }

            return points;
        }

        /// <summary>Sets spawn points.</summary>
        /// <param name="spawnPoints">The spawn points value.</param>
        public void SetSpawnPoints(
            GFFType16[] spawnPoints)
        {
            List<GFFType16> points =
                new List<GFFType16>();

            if (spawnPoints != null)
            {
                foreach (GFFType16 point in spawnPoints)
                {
                    points.Add(CopySpawnPoint(point));
                }
            }

            this._spawnPoints.Clear();

            this._spawnPoints.AddRange(points);

            ClearSpawnPointSelection();
        }

        /// <summary>Gets spawn point.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>CopySpawnPoint( this._spawnPoints[index])</c>.</returns>
        public GFFType16 GetSpawnPoint(int index)
        {
            ValidateSpawnPointIndex(index);

            return CopySpawnPoint(
                this._spawnPoints[index]);
        }

        /// <summary>Sets spawn point.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="point">The point value.</param>
        public void SetSpawnPoint(
            int index,
            GFFType16 point)
        {
            ValidateSpawnPointIndex(index);

            this._spawnPoints[index] =
                CopySpawnPoint(point);

            if (index == this.SelectedSpawnPointIndex)
            {
                UpdateSelectedSpawnPointBearing();
            }
        }

        /// <summary>Adds spawn point.</summary>
        /// <param name="point">The point value.</param>
        /// <returns>The value of <c>this.SpawnPointCount - 1</c>.</returns>
        public int AddSpawnPoint(
            GFFType16 point)
        {
            this._spawnPoints.Add(
                CopySpawnPoint(point));

            return this.SpawnPointCount - 1;
        }

        /// <summary>Adds spawn point.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <param name="bearing">The bearing value.</param>
        /// <returns>The value of <c>AddSpawnPoint(point)</c>.</returns>
        public int AddSpawnPoint(
            float x,
            float y,
            float z,
            float bearing)
        {
            GFFType16 point = new GFFType16();

            point.X = x;
            point.Y = y;
            point.Z = z;
            point.W = bearing;

            return AddSpawnPoint(point);
        }

        /// <summary>Adds spawn point from angle.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <param name="angle">The angle value.</param>
        /// <returns>The value of <c>AddSpawnPoint( x, y, z, bearing)</c>.</returns>
        public int AddSpawnPointFromAngle(
            float x,
            float y,
            float z,
            double angle)
        {
            float bearing =
                clsModuleOrientation
                    .AngleToSpawnPointBearing(angle);

            return AddSpawnPoint(
                x,
                y,
                z,
                bearing);
        }

        /// <summary>Performs the duplicate spawn point operation.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>AddSpawnPoint( GetSpawnPoint(index))</c>.</returns>
        public int DuplicateSpawnPoint(int index)
        {
            return AddSpawnPoint(
                GetSpawnPoint(index));
        }

        /// <summary>Removes spawn point.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveSpawnPoint(int index)
        {
            ValidateSpawnPointIndex(index);

            this._spawnPoints.RemoveAt(index);

            if (index == this.SelectedSpawnPointIndex)
            {
                ClearSpawnPointSelection();
            }
            else if (index <
                this.SelectedSpawnPointIndex)
            {
                this._selectedSpawnPointIndex--;
            }
        }

        /// <summary>Clears spawn points.</summary>
        public void ClearSpawnPoints()
        {
            this._spawnPoints.Clear();

            ClearSpawnPointSelection();
        }

        #endregion

        #region Spawn Point Selection

        /// <summary>Selects spawn point.</summary>
        /// <param name="index">The index value.</param>
        public void SelectSpawnPoint(int index)
        {
            if (index == -1)
            {
                ClearSpawnPointSelection();
                return;
            }

            ValidateSpawnPointIndex(index);

            this._selectedSpawnPointIndex = index;

            UpdateSelectedSpawnPointBearing();
        }

        /// <summary>Clears spawn point selection.</summary>
        public void ClearSpawnPointSelection()
        {
            this._selectedSpawnPointIndex = -1;

            this._spawnPointBearing = 0.0F;

            this._spawnPointXYAngle = 0.0;
        }

        /// <summary>Updates selected spawn point bearing.</summary>
        private void UpdateSelectedSpawnPointBearing()
        {
            if (!this.HasSelectedSpawnPoint)
            {
                return;
            }

            GFFType16 point =
                this._spawnPoints[
                    this.SelectedSpawnPointIndex];

            this._spawnPointBearing = point.W;

            this._spawnPointXYAngle =
                clsModuleOrientation
                    .SpawnPointBearingToAngle(
                        point.W);
        }

        #endregion

        #region Spawn Point Position

        /// <summary>Sets spawn point position.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void SetSpawnPointPosition(
            int index,
            float x,
            float y,
            float z)
        {
            GFFType16 point = GetSpawnPoint(index);

            point.X = x;
            point.Y = y;
            point.Z = z;

            SetSpawnPoint(index, point);
        }

        /// <summary>Sets selected spawn point position.</summary>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void SetSelectedSpawnPointPosition(
            float x,
            float y,
            float z)
        {
            ValidateSelectedSpawnPoint();

            SetSpawnPointPosition(
                this.SelectedSpawnPointIndex,
                x,
                y,
                z);
        }

        /// <summary>Performs the translate spawn point operation.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void TranslateSpawnPoint(
            int index,
            float x,
            float y,
            float z)
        {
            GFFType16 point = GetSpawnPoint(index);

            SetSpawnPointPosition(
                index,
                point.X + x,
                point.Y + y,
                point.Z + z);
        }

        #endregion

        #region Spawn Point Orientation

        /// <summary>Performs the setup orientation indicators spawn point bearing operation.</summary>
        public void SetupOrientationIndicatorsSpawnPointBearing()
        {
            this._spawnPointXYAngle =
                clsModuleOrientation
                    .SpawnPointBearingToAngle(
                        this._spawnPointBearing);
        }

        /// <summary>Performs the setup orientation indicators spawn point bearing operation.</summary>
        /// <param name="xOrientation">The x orientation value.</param>
        /// <param name="yOrientation">The y orientation value.</param>
        public void SetupOrientationIndicatorsSpawnPointBearing(
            float xOrientation,
            float yOrientation)
        {
            double angle =
                clsModuleOrientation.OrientationToAngle(
                    xOrientation,
                    yOrientation);

            SetSpawnPointAngle(angle);
        }

        /// <summary>Sets spawn point bearing.</summary>
        /// <param name="bearing">The bearing value.</param>
        public void SetSpawnPointBearing(float bearing)
        {
            clsModuleOrientation.ValidateFinite(
                bearing,
                "bearing");

            this._spawnPointBearing = bearing;

            this._spawnPointXYAngle =
                clsModuleOrientation
                    .SpawnPointBearingToAngle(
                        bearing);

            if (this.HasSelectedSpawnPoint)
            {
                GFFType16 point = GetSpawnPoint(
                    this.SelectedSpawnPointIndex);

                point.W = bearing;

                this._spawnPoints[
                    this.SelectedSpawnPointIndex] =
                    point;
            }
        }

        /// <summary>Sets spawn point bearing.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="bearing">The bearing value.</param>
        public void SetSpawnPointBearing(
            int index,
            float bearing)
        {
            GFFType16 point = GetSpawnPoint(index);

            point.W = bearing;

            SetSpawnPoint(index, point);
        }

        /// <summary>Sets spawn point angle.</summary>
        /// <param name="angle">The angle value.</param>
        public void SetSpawnPointAngle(double angle)
        {
            float bearing =
                clsModuleOrientation
                    .AngleToSpawnPointBearing(angle);

            SetSpawnPointBearing(bearing);
        }

        /// <summary>Sets spawn point angle.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="angle">The angle value.</param>
        public void SetSpawnPointAngle(
            int index,
            double angle)
        {
            SetSpawnPointBearing(
                index,
                clsModuleOrientation
                    .AngleToSpawnPointBearing(angle));
        }

        /// <summary>Gets spawn point bearing.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetSpawnPoint(index).W</c>.</returns>
        public float GetSpawnPointBearing(int index)
        {
            return GetSpawnPoint(index).W;
        }

        /// <summary>Gets spawn point angle.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>clsModuleOrientation .SpawnPointBearingToAngle( GetSpawnPointBearing(index))</c>.</returns>
        public double GetSpawnPointAngle(int index)
        {
            return clsModuleOrientation
                .SpawnPointBearingToAngle(
                    GetSpawnPointBearing(index));
        }

        /// <summary>Performs the rotate spawn point operation.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="degrees">The degrees value.</param>
        public void RotateSpawnPoint(
            int index,
            double degrees)
        {
            SetSpawnPointAngle(
                index,
                GetSpawnPointAngle(index) + degrees);
        }

        #endregion

        #region Resource Type Management

        /// <summary>Performs the setup for item type operation.</summary>
        /// <param name="itemType">The item type value.</param>
        public void SetupForItemType(int itemType)
        {
            SetupForItemType(
                (ModuleItemType)itemType);
        }

        /// <summary>Performs the setup for item type operation.</summary>
        /// <param name="itemType">The item type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: itemType.</exception>
        public void SetupForItemType(
            ModuleItemType itemType)
        {
            if (!Enum.IsDefined(
                typeof(ModuleItemType),
                itemType))
            {
                throw new ArgumentOutOfRangeException(
                    "itemType");
            }

            this._itemType = itemType;

            this._linkedToFieldsEnabled =
                this.SupportsLinkedTo;
        }

        /// <summary>Gets item type name.</summary>
        /// <param name="itemType">The item type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: itemType.</exception>
        public static string GetItemTypeName(
            ModuleItemType itemType)
        {
            switch (itemType)
            {
                case ModuleItemType.Camera:
                    return "Camera";

                case ModuleItemType.Creature:
                    return "Creature";

                case ModuleItemType.Door:
                    return "Door";

                case ModuleItemType.Trigger:
                    return "Trigger";

                case ModuleItemType.Placeable:
                    return "Placeable";

                case ModuleItemType.Sound:
                    return "Sound";

                case ModuleItemType.Merchant:
                    return "Merchant";

                case ModuleItemType.Waypoint:
                    return "Waypoint";

                case ModuleItemType.Encounter:
                    return "Encounter";

                case ModuleItemType.Undefined:
                    return "Module Item";

                default:
                    throw new ArgumentOutOfRangeException(
                        "itemType");
            }
        }

        /// <summary>Gets supported item types.</summary>
        /// <returns>The resulting <c>ModuleItemType[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static ModuleItemType[] GetSupportedItemTypes()
        {
            return new ModuleItemType[]
            {
                ModuleItemType.Camera,
                ModuleItemType.Creature,
                ModuleItemType.Door,
                ModuleItemType.Trigger,
                ModuleItemType.Placeable,
                ModuleItemType.Sound,
                ModuleItemType.Merchant,
                ModuleItemType.Waypoint,
                ModuleItemType.Encounter
            };
        }

        /// <summary>Gets resource extension.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetResourceExtension()
        {
            switch (this.ItemType)
            {
                case ModuleItemType.Creature:
                    return ".utc";

                case ModuleItemType.Door:
                    return ".utd";

                case ModuleItemType.Trigger:
                    return ".utt";

                case ModuleItemType.Placeable:
                    return ".utp";

                case ModuleItemType.Sound:
                    return ".uts";

                case ModuleItemType.Merchant:
                    return ".utm";

                case ModuleItemType.Waypoint:
                    return ".utw";

                case ModuleItemType.Encounter:
                    return ".ute";

                default:
                    return String.Empty;
            }
        }

        /// <summary>Gets resource file name.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetResourceFileName()
        {
            if (!this.HasResRef)
            {
                return String.Empty;
            }

            return this.ResRef.Trim() +
                GetResourceExtension();
        }

        /// <summary>Gets git list name.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetGITListName()
        {
            switch (this.ItemType)
            {
                case ModuleItemType.Camera:
                    return "CameraList";

                case ModuleItemType.Creature:
                    return "Creature List";

                case ModuleItemType.Door:
                    return "Door List";

                case ModuleItemType.Trigger:
                    return "TriggerList";

                case ModuleItemType.Placeable:
                    return "Placeable List";

                case ModuleItemType.Sound:
                    return "SoundList";

                case ModuleItemType.Merchant:
                    return "StoreList";

                case ModuleItemType.Waypoint:
                    return "WaypointList";

                case ModuleItemType.Encounter:
                    return "Encounter List";

                default:
                    return String.Empty;
            }
        }

        #endregion

        #region Validation

        /// <summary>Evaluates the IsValidResRef predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsValidResRef(string resRef)
        {
            if (String.IsNullOrWhiteSpace(resRef))
            {
                return false;
            }

            if (resRef.Length > 16)
            {
                return false;
            }

            foreach (char character in resRef)
            {
                bool valid =
                    (character >= 'a' &&
                     character <= 'z') ||
                    (character >= 'A' &&
                     character <= 'Z') ||
                    (character >= '0' &&
                     character <= '9') ||
                    character == '_';

                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Evaluates the IsFinite predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>!Single.IsNaN(value) &amp;&amp; !Single.IsInfinity(value)</c>.</returns>
        private static bool IsFinite(float value)
        {
            return !Single.IsNaN(value) &&
                !Single.IsInfinity(value);
        }

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (this.ItemType ==
                ModuleItemType.Undefined)
            {
                errors.Add(
                    "No module item type has been configured.");
            }

            if (this.SupportsResourceReference &&
                !IsValidResRef(this.ResRef))
            {
                errors.Add(
                    "The resource reference is invalid.");
            }

            if (!IsFinite(this.XPosition) ||
                !IsFinite(this.YPosition) ||
                !IsFinite(this.ZPosition))
            {
                errors.Add(
                    "The item position contains invalid coordinates.");
            }

            if (this.IsCamera)
            {
                if (this.CameraID < 0)
                {
                    errors.Add(
                        "The camera ID is invalid.");
                }

                if (!IsFinite(this.CameraFieldOfView) ||
                    this.CameraFieldOfView <= 0.0F ||
                    this.CameraFieldOfView >= 180.0F)
                {
                    errors.Add(
                        "The camera field of view is invalid.");
                }

                if (!IsFinite(this.CameraHeight) ||
                    !IsFinite(this.CameraPitch))
                {
                    errors.Add(
                        "The camera height or pitch is invalid.");
                }

                if (!IsFinite(this.CameraMicRange) ||
                    this.CameraMicRange < 0.0F)
                {
                    errors.Add(
                        "The camera microphone range is invalid.");
                }

                if (!clsModuleOrientation
                    .IsUnitQuaternion(
                        this.CameraOrientationQuat))
                {
                    errors.Add(
                        "The camera quaternion is invalid.");
                }
            }

            return errors.ToArray();
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        #endregion

        #region Object Management

        /// <summary>Resets the current object.</summary>
        public void Reset()
        {
            this._itemType =
                ModuleItemType.Undefined;

            this.ResRef = String.Empty;

            this.Tag = String.Empty;

            this.LocalizedName = String.Empty;

            this.NameLang = 0;

            this.WaypointLinkedTo = String.Empty;

            this.WaypointMapNote = String.Empty;

            this.WaypointHasMapNote = false;

            this.WaypointMapNoteEnabled = false;

            this._linkedToFieldsEnabled = false;

            ResetPosition();

            ResetOrientation();

            ResetCamera();

            ClearTransition();

            ClearSpawnPoints();
        }

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>editor</c>.</returns>
        public clsModuleItemBaseEditor Clone()
        {
            clsModuleItemBaseEditor editor =
                new clsModuleItemBaseEditor(
                    this.ItemType);

            editor.ResRef = this.ResRef;

            editor.Tag = this.Tag;

            editor.LocalizedName =
                this.LocalizedName;

            editor.NameLang = this.NameLang;

            editor.Position = this.Position;

            editor.SetOrientation(
                this.XOrientation,
                this.YOrientation);

            editor.DoorLinkedTo =
                this.DoorLinkedTo;

            editor.DoorLinkedToFlags =
                this.DoorLinkedToFlags;

            editor.DoorLinkedToModule =
                this.DoorLinkedToModule;

            editor.DoorLinkedToTransitionDestin =
                this.DoorLinkedToTransitionDestin;

            editor.WaypointLinkedTo =
                this.WaypointLinkedTo;

            editor.WaypointMapNote =
                this.WaypointMapNote;

            editor.WaypointHasMapNote =
                this.WaypointHasMapNote;

            editor.WaypointMapNoteEnabled =
                this.WaypointMapNoteEnabled;

            editor.CameraID = this.CameraID;

            editor.CameraFieldOfView =
                this.CameraFieldOfView;

            editor.CameraHeight =
                this.CameraHeight;

            editor.CameraMicRange =
                this.CameraMicRange;

            editor.CameraPitch =
                this.CameraPitch;

            editor._cameraOrientationQuat =
                this.CameraOrientationQuat;

            editor._cameraOrientationEulerAngles =
                this.CameraOrientationEulerAngles;

            editor.SpawnPoints = this.SpawnPoints;

            editor.SelectedSpawnPointIndex =
                this.SelectedSpawnPointIndex;

            editor.SpawnPointBearing =
                this.SpawnPointBearing;

            editor._linkedToFieldsEnabled =
                this._linkedToFieldsEnabled;

            return editor;
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (this.HasResRef)
            {
                return this.ItemTypeName +
                    ": " +
                    this.ResRef;
            }

            return this.ItemTypeName;
        }

        #endregion
    }
}