using System;
using System.Collections.Generic;
using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Editor.ItemProperties;

namespace Odyssey.Classes.Systems.Editor.Items
{
    public sealed class UTIItemProperty
    {
        public const int NoSelection = -1;
        public const int NoParameter = 255;
        public const int DefaultChance = 100;

        #region Properties

        public int PropertyID { get; set; }
        public int SubtypeID { get; set; }
        public int CostTableID { get; set; }
        public int CostValueID { get; set; }

        public int Param1ID { get; set; }
        public int Param1ValueID { get; set; }

        public int Param2ID { get; set; }
        public int Param2ValueID { get; set; }

        public int UpgradeID { get; set; }
        public int ChanceAppear { get; set; }

        public string PropertyName { get; set; }
        public string SubtypeName { get; set; }
        public string CostTableName { get; set; }
        public string CostValueName { get; set; }

        public string Param1Name { get; set; }
        public string Param1ValueName { get; set; }

        public string Param2Name { get; set; }
        public string Param2ValueName { get; set; }

        public string UpgradeName { get; set; }

        public bool HasSubtype
        {
            get { return SubtypeID >= 0; }
        }

        public bool HasCostTable
        {
            get { return CostTableID > 0; }
        }

        public bool HasParam1
        {
            get
            {
                return Param1ID >= 0 &&
                       Param1ID < NoParameter;
            }
        }

        public bool HasParam2
        {
            get
            {
                return Param2ID >= 0 &&
                       Param2ID < NoParameter;
            }
        }

        public bool HasUpgrade
        {
            get { return UpgradeID >= 0; }
        }

        public bool IsGuaranteed
        {
            get { return ChanceAppear == 100; }
        }

        public bool IsValid
        {
            get { return GetValidationErrors().Count == 0; }
        }

        #endregion

        #region Constructors

        public UTIItemProperty()
        {
            PropertyID = NoSelection;
            SubtypeID = 0;
            CostTableID = 0;
            CostValueID = 0;

            Param1ID = NoParameter;
            Param1ValueID = 0;

            Param2ID = NoSelection;
            Param2ValueID = NoSelection;

            UpgradeID = NoSelection;
            ChanceAppear = DefaultChance;

            PropertyName = String.Empty;
            SubtypeName = String.Empty;
            CostTableName = String.Empty;
            CostValueName = String.Empty;

            Param1Name = String.Empty;
            Param1ValueName = String.Empty;

            Param2Name = String.Empty;
            Param2ValueName = String.Empty;

            UpgradeName = String.Empty;
        }

        public UTIItemProperty(
            int propertyID,
            int subtypeID,
            int costTableID,
            int costValueID)
            : this()
        {
            PropertyID = propertyID;
            SubtypeID = subtypeID;
            CostTableID = costTableID;
            CostValueID = costValueID;
        }

        public UTIItemProperty(ItemPropertySelection selection)
            : this(selection, DefaultChance)
        {
        }

        public UTIItemProperty(
            ItemPropertySelection selection,
            int chanceAppear)
            : this()
        {
            LoadSelection(selection);
            ChanceAppear = chanceAppear;
            Validate();
        }

        #endregion

        #region Selection System

        public void LoadSelection(ItemPropertySelection selection)
        {
            if (selection == null)
                throw new ArgumentNullException("selection");

            PropertyID = selection.PropertyID;
            SubtypeID = selection.SubtypeID;
            CostTableID = selection.CostTableID;
            CostValueID = selection.CostTableValue;

            Param1ID = selection.Param1ID < 0
                ? NoParameter
                : selection.Param1ID;

            Param1ValueID = Param1ID == NoParameter
                ? 0
                : selection.Param1Value;

            Param2ID = selection.Param2ID;

            Param2ValueID = Param2ID < 0
                ? NoSelection
                : selection.Param2Value;

            UpgradeID = selection.UpgradeID;

            PropertyName = selection.PropertyName;
            SubtypeName = selection.SubtypeName;
            CostTableName = selection.CostTableName;
            CostValueName = selection.CostValueName;

            Param1Name = selection.Param1Name;
            Param2Name = selection.Param2Name;
            UpgradeName = selection.UpgradeName;

            Param1ValueName = String.Empty;
            Param2ValueName = String.Empty;
        }

        public ItemPropertySelection GetSelection()
        {
            ItemPropertySelection selection =
                new ItemPropertySelection();

            selection.PropertyID = PropertyID;
            selection.SubtypeID = SubtypeID;
            selection.CostTableID = CostTableID;
            selection.CostTableValue = CostValueID;

            selection.Param1ID = HasParam1
                ? Param1ID
                : NoSelection;

            selection.Param1Value = HasParam1
                ? Param1ValueID
                : 0;

            selection.Param2ID = HasParam2
                ? Param2ID
                : NoSelection;

            selection.Param2Value = HasParam2
                ? Param2ValueID
                : 0;

            selection.UpgradeID = UpgradeID;

            selection.PropertyName = PropertyName;
            selection.SubtypeName = SubtypeName;
            selection.CostTableName = CostTableName;
            selection.CostValueName = CostValueName;

            selection.Param1Name = Param1Name;
            selection.Param2Name = Param2Name;
            selection.UpgradeName = UpgradeName;

            return selection;
        }

        #endregion

        #region Parameter System

        public void SetParam1(int parameterID, int valueID)
        {
            ValidateParameter(parameterID, valueID);

            Param1ID = parameterID;
            Param1ValueID = valueID;
        }

        public void SetParam2(int parameterID, int valueID)
        {
            ValidateParameter(parameterID, valueID);

            Param2ID = parameterID;
            Param2ValueID = valueID;
        }

        public void ClearParam1()
        {
            Param1ID = NoParameter;
            Param1ValueID = 0;

            Param1Name = String.Empty;
            Param1ValueName = String.Empty;
        }

        public void ClearParam2()
        {
            Param2ID = NoSelection;
            Param2ValueID = NoSelection;

            Param2Name = String.Empty;
            Param2ValueName = String.Empty;
        }

        public void ClearParameters()
        {
            ClearParam1();
            ClearParam2();
        }

        private static void ValidateParameter(
            int parameterID,
            int valueID)
        {
            if (parameterID < 0 || parameterID >= NoParameter)
                throw new ArgumentOutOfRangeException("parameterID");

            if (valueID < 0 || valueID > Byte.MaxValue)
                throw new ArgumentOutOfRangeException("valueID");
        }

        #endregion

        #region Upgrade System

        public void SetUpgrade(int upgradeID)
        {
            if (upgradeID < 0 || upgradeID > Byte.MaxValue)
                throw new ArgumentOutOfRangeException("upgradeID");

            UpgradeID = upgradeID;
        }

        public void ClearUpgrade()
        {
            UpgradeID = NoSelection;
            UpgradeName = String.Empty;
        }

        #endregion

        #region Chance System

        public void SetChance(int chance)
        {
            if (chance < 0 || chance > 100)
                throw new ArgumentOutOfRangeException("chance");

            ChanceAppear = chance;
        }

        public void SetGuaranteed()
        {
            ChanceAppear = 100;
        }

        public void SetDisabled()
        {
            ChanceAppear = 0;
        }

        #endregion

        #region Validation System

        public List<string> GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (PropertyID < 0 || PropertyID > UInt16.MaxValue)
                errors.Add("PropertyID must be a valid WORD value.");

            if (SubtypeID < 0 || SubtypeID > UInt16.MaxValue)
                errors.Add("SubtypeID must be a valid WORD value.");

            if (CostTableID < 0 || CostTableID > Byte.MaxValue)
                errors.Add("CostTableID must be a valid BYTE value.");

            if (CostValueID < 0 || CostValueID > UInt16.MaxValue)
                errors.Add("CostValueID must be a valid WORD value.");

            if (Param1ID < -1 || Param1ID > Byte.MaxValue)
                errors.Add("Param1ID is outside the supported range.");

            if (Param1ValueID < -1 ||
                Param1ValueID > Byte.MaxValue)
            {
                errors.Add("Param1ValueID is outside the supported range.");
            }

            if (HasParam1 && Param1ValueID < 0)
                errors.Add("Param1 requires a valid parameter value.");

            if (Param2ID < -1 || Param2ID > Byte.MaxValue)
                errors.Add("Param2ID is outside the supported range.");

            if (Param2ValueID < -1 ||
                Param2ValueID > Byte.MaxValue)
            {
                errors.Add("Param2ValueID is outside the supported range.");
            }

            if (HasParam2 && Param2ValueID < 0)
                errors.Add("Param2 requires a valid parameter value.");

            if (UpgradeID < -1 || UpgradeID > Byte.MaxValue)
                errors.Add("UpgradeID is outside the supported range.");

            if (ChanceAppear < 0 || ChanceAppear > 100)
                errors.Add("ChanceAppear must be between 0 and 100.");

            return errors;
        }

        public void Validate()
        {
            List<string> errors = GetValidationErrors();

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    String.Join(Environment.NewLine, errors.ToArray()));
            }
        }

        #endregion

        #region GFF Serialization System

        public GFF_Struct BuildGFFStructure()
        {
            Validate();

            List<GFF_Field> fields = new List<GFF_Field>();

            fields.Add(new GFF_Field(
                GFFField.GFF_word,
                "PropertyName",
                (ushort)PropertyID));

            fields.Add(new GFF_Field(
                GFFField.GFF_word,
                "Subtype",
                (ushort)SubtypeID));

            fields.Add(new GFF_Field(
                GFFField.GFF_byte,
                "CostTable",
                (byte)CostTableID));

            fields.Add(new GFF_Field(
                GFFField.GFF_word,
                "CostValue",
                (ushort)CostValueID));

            fields.Add(new GFF_Field(
                GFFField.GFF_byte,
                "Param1",
                (byte)(Param1ID < 0 ? NoParameter : Param1ID)));

            fields.Add(new GFF_Field(
                GFFField.GFF_byte,
                "Param1Value",
                (byte)(Param1ValueID < 0 ? 0 : Param1ValueID)));

            if (Param2ID != NoSelection)
            {
                fields.Add(new GFF_Field(
                    GFFField.GFF_byte,
                    "Param2",
                    (byte)Param2ID));

                fields.Add(new GFF_Field(
                    GFFField.GFF_byte,
                    "Param2Value",
                    (byte)(Param2ValueID < 0 ? 0 : Param2ValueID)));
            }

            if (UpgradeID != NoSelection)
            {
                fields.Add(new GFF_Field(
                    GFFField.GFF_byte,
                    "UpgradeType",
                    (byte)UpgradeID));
            }

            fields.Add(new GFF_Field(
                GFFField.GFF_byte,
                "ChanceAppear",
                (byte)ChanceAppear));

            GFF_Struct structure = new GFF_Struct();

            structure.type = 0;
            structure.fieldCount = fields.Count;
            structure.fields = fields.ToArray();

            return structure;
        }

        #endregion

        #region Copy System

        public UTIItemProperty Clone()
        {
            return (UTIItemProperty)MemberwiseClone();
        }

        public bool Matches(UTIItemProperty property)
        {
            if (property == null)
                return false;

            return PropertyID == property.PropertyID &&
                   SubtypeID == property.SubtypeID &&
                   CostTableID == property.CostTableID &&
                   CostValueID == property.CostValueID &&
                   Param1ID == property.Param1ID &&
                   Param1ValueID == property.Param1ValueID &&
                   Param2ID == property.Param2ID &&
                   Param2ValueID == property.Param2ValueID &&
                   UpgradeID == property.UpgradeID &&
                   ChanceAppear == property.ChanceAppear;
        }

        #endregion

        #region Information System

        public string GetInformation()
        {
            return String.Format(
                "Property: {0} ({1}){10}" +
                "Subtype: {2} ({3}){10}" +
                "Cost Table: {4}{10}" +
                "Cost Value: {5}{10}" +
                "Param1: {6}{10}" +
                "Param2: {7}{10}" +
                "Upgrade: {8}{10}" +
                "Chance: {9}%",
                PropertyName,
                PropertyID,
                SubtypeName,
                SubtypeID,
                CostTableID,
                CostValueID,
                Param1ID,
                Param2ID,
                UpgradeID,
                ChanceAppear,
                Environment.NewLine);
        }

        public override string ToString()
        {
            if (!String.IsNullOrEmpty(PropertyName))
                return PropertyName;

            return "Item Property " + PropertyID.ToString();
        }

        #endregion
    }
}