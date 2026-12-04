using System;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;

namespace Odyssey.Classes.Systems.Editor.Modules
{
    public class clsModuleItemBaseEditor
    {
        #region Fields

        private ModuleItemType _itemType;

        private float _xOrientation;

        private float _yOrientation;

        private double _xyAngle;

        private float _spawnPointBearing;

        private double _spawnPointXYAngle;

        private GFFType16 _cameraOrientationQuat;

        private GFFType17 _cameraOrientationEulerAngles;

        private readonly List<GFFType16> _spawnPoints =
            new List<GFFType16>();

        private int _selectedSpawnPointIndex;

        private bool _linkedToFieldsEnabled;

        #endregion

        #region Constructors

        public clsModuleItemBaseEditor()
        {
            Reset();
        }

        public clsModuleItemBaseEditor(
            int itemType)
            : this()
        {
            SetupForItemType(itemType);
        }

        public clsModuleItemBaseEditor(
            ModuleItemType itemType)
            : this()
        {
            SetupForItemType(itemType);
        }

        #endregion

        #region General Properties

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

        public string ResRef { get; set; }

        public string Tag { get; set; }

        public string LocalizedName { get; set; }

        public int NameLang { get; set; }

        public float XPosition { get; set; }

        public float YPosition { get; set; }

        public float ZPosition { get; set; }

        public string ItemTypeName
        {
            get
            {
                return GetItemTypeName(this.ItemType);
            }
        }

        public string EditorTitle
        {
            get
            {
                return this.ItemTypeName +
                    " Properties";
            }
        }

        public bool HasResRef
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.ResRef);
            }
        }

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

        public bool IsCamera
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Camera;
            }
        }

        public bool IsCreature
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Creature;
            }
        }

        public bool IsDoor
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Door;
            }
        }

        public bool IsTrigger
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Trigger;
            }
        }

        public bool IsPlaceable
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Placeable;
            }
        }

        public bool IsSound
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Sound;
            }
        }

        public bool IsMerchant
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Merchant;
            }
        }

        public bool IsWaypoint
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Waypoint;
            }
        }

        public bool IsEncounter
        {
            get
            {
                return this.ItemType ==
                    ModuleItemType.Encounter;
            }
        }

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

        public bool UsesOrientationVector
        {
            get
            {
                return this.IsCreature ||
                    this.IsMerchant ||
                    this.IsWaypoint;
            }
        }

        public bool UsesScalarBearing
        {
            get
            {
                return this.IsDoor ||
                    this.IsPlaceable;
            }
        }

        public bool SupportsLinkedTo
        {
            get
            {
                return this.IsDoor ||
                    this.IsTrigger ||
                    this.IsWaypoint;
            }
        }

        public bool SupportsSpawnPoints
        {
            get
            {
                return this.IsEncounter;
            }
        }

        public bool SupportsCameraOrientation
        {
            get
            {
                return this.IsCamera;
            }
        }

        public bool SupportsTagEditing
        {
            get
            {
                return this.IsDoor ||
                    this.IsWaypoint;
            }
        }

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

        public void ResetPosition()
        {
            SetPosition(
                0.0F,
                0.0F,
                0.0F);
        }

        #endregion

        #region Orientation Properties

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

        public void SetupOrientationIndicators()
        {
            this._xyAngle =
                clsModuleOrientation.OrientationToAngle(
                    this._xOrientation,
                    this._yOrientation);
        }

        public void SetupOrientationIndicators(
            float xOrientation,
            float yOrientation)
        {
            SetOrientation(
                xOrientation,
                yOrientation);
        }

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

        public void Rotate(double degrees)
        {
            SetOrientationAngle(
                this._xyAngle + degrees);
        }

        public void ResetOrientation()
        {
            SetOrientationAngle(0.0);
        }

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

        public float GetBearing(int modItemType)
        {
            return GetBearing(
                (ModuleItemType)modItemType);
        }

        public float GetBearing(
            ModuleItemType modItemType)
        {
            return clsModuleOrientation.AngleToBearing(
                modItemType,
                this._xyAngle);
        }

        public void SetBearing(
            int modItemType,
            float bearing)
        {
            SetBearing(
                (ModuleItemType)modItemType,
                bearing);
        }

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

        public string DoorLinkedTo { get; set; }

        public byte DoorLinkedToFlags { get; set; }

        public string DoorLinkedToModule { get; set; }

        public string DoorLinkedToTransitionDestin
        {
            get;
            set;
        }

        public string WaypointLinkedTo { get; set; }

        public string WaypointMapNote { get; set; }

        public bool WaypointHasMapNote { get; set; }

        public bool WaypointMapNoteEnabled { get; set; }

        public bool LinkedToFieldsEnabled
        {
            get
            {
                return this.SupportsLinkedTo &&
                    this._linkedToFieldsEnabled;
            }
        }

        public bool HasLinkedModule
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    this.DoorLinkedToModule);
            }
        }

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

        public void EnableLinkedToFields()
        {
            this._linkedToFieldsEnabled = true;
        }

        public void DisableLinkedToFields()
        {
            this._linkedToFieldsEnabled = false;
        }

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

        public int CameraID { get; set; }

        public float CameraFieldOfView { get; set; }

        public float CameraHeight { get; set; }

        public float CameraMicRange { get; set; }

        public float CameraPitch { get; set; }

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

        public void ResetCameraOrientation()
        {
            SetCameraEulerAngles(
                0.0F,
                0.0F,
                0.0F);
        }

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

        public int SpawnPointCount
        {
            get
            {
                return this._spawnPoints.Count;
            }
        }

        public bool HasSpawnPoints
        {
            get
            {
                return this.SpawnPointCount > 0;
            }
        }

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

        public bool HasSelectedSpawnPoint
        {
            get
            {
                return this.SelectedSpawnPointIndex >= 0 &&
                    this.SelectedSpawnPointIndex <
                    this.SpawnPointCount;
            }
        }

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

        private void ValidateSpawnPointIndex(int index)
        {
            if (index < 0 ||
                index >= this.SpawnPointCount)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        private void ValidateSelectedSpawnPoint()
        {
            if (!this.HasSelectedSpawnPoint)
            {
                throw new InvalidOperationException(
                    "No encounter spawn point is selected.");
            }
        }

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

        public GFFType16 GetSpawnPoint(int index)
        {
            ValidateSpawnPointIndex(index);

            return CopySpawnPoint(
                this._spawnPoints[index]);
        }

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

        public int AddSpawnPoint(
            GFFType16 point)
        {
            this._spawnPoints.Add(
                CopySpawnPoint(point));

            return this.SpawnPointCount - 1;
        }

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

        public int DuplicateSpawnPoint(int index)
        {
            return AddSpawnPoint(
                GetSpawnPoint(index));
        }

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

        public void ClearSpawnPoints()
        {
            this._spawnPoints.Clear();

            ClearSpawnPointSelection();
        }

        #endregion

        #region Spawn Point Selection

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

        public void ClearSpawnPointSelection()
        {
            this._selectedSpawnPointIndex = -1;

            this._spawnPointBearing = 0.0F;

            this._spawnPointXYAngle = 0.0;
        }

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

        public void SetupOrientationIndicatorsSpawnPointBearing()
        {
            this._spawnPointXYAngle =
                clsModuleOrientation
                    .SpawnPointBearingToAngle(
                        this._spawnPointBearing);
        }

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

        public void SetSpawnPointBearing(
            int index,
            float bearing)
        {
            GFFType16 point = GetSpawnPoint(index);

            point.W = bearing;

            SetSpawnPoint(index, point);
        }

        public void SetSpawnPointAngle(double angle)
        {
            float bearing =
                clsModuleOrientation
                    .AngleToSpawnPointBearing(angle);

            SetSpawnPointBearing(bearing);
        }

        public void SetSpawnPointAngle(
            int index,
            double angle)
        {
            SetSpawnPointBearing(
                index,
                clsModuleOrientation
                    .AngleToSpawnPointBearing(angle));
        }

        public float GetSpawnPointBearing(int index)
        {
            return GetSpawnPoint(index).W;
        }

        public double GetSpawnPointAngle(int index)
        {
            return clsModuleOrientation
                .SpawnPointBearingToAngle(
                    GetSpawnPointBearing(index));
        }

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

        public void SetupForItemType(int itemType)
        {
            SetupForItemType(
                (ModuleItemType)itemType);
        }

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

        public string GetResourceFileName()
        {
            if (!this.HasResRef)
            {
                return String.Empty;
            }

            return this.ResRef.Trim() +
                GetResourceExtension();
        }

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

        private static bool IsFinite(float value)
        {
            return !Single.IsNaN(value) &&
                !Single.IsInfinity(value);
        }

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

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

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