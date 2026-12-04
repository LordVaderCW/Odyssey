// Odyssey SDK: UTIItemProperty.cs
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
using Odyssey.Classes.Systems.Editor.ItemProperties;

namespace Odyssey.Classes.Systems.Editor.Items
{
    /// <summary>Provides uti item property functionality in the Odyssey.Classes.Systems.Editor.Items namespace.</summary>
    public sealed class UTIItemProperty
    {
        /// <summary>Stores the no selection.</summary>
        public const int NoSelection = -1;
        /// <summary>Stores the no parameter.</summary>
        public const int NoParameter = 255;
        /// <summary>Stores the default chance.</summary>
        public const int DefaultChance = 100;

        #region Properties

        /// <summary>Gets or sets the property id.</summary>
        public int PropertyID { get; set; }
        /// <summary>Gets or sets the subtype id.</summary>
        public int SubtypeID { get; set; }
        /// <summary>Gets or sets the cost table id.</summary>
        public int CostTableID { get; set; }
        /// <summary>Gets or sets the cost value id.</summary>
        public int CostValueID { get; set; }

        /// <summary>Gets or sets the param1 id.</summary>
        public int Param1ID { get; set; }
        /// <summary>Gets or sets the param1 value id.</summary>
        public int Param1ValueID { get; set; }

        /// <summary>Gets or sets the param2 id.</summary>
        public int Param2ID { get; set; }
        /// <summary>Gets or sets the param2 value id.</summary>
        public int Param2ValueID { get; set; }

        /// <summary>Gets or sets the upgrade id.</summary>
        public int UpgradeID { get; set; }
        /// <summary>Gets or sets the chance appear.</summary>
        public int ChanceAppear { get; set; }

        /// <summary>Gets or sets the property name.</summary>
        public string PropertyName { get; set; }
        /// <summary>Gets or sets the subtype name.</summary>
        public string SubtypeName { get; set; }
        /// <summary>Gets or sets the cost table name.</summary>
        public string CostTableName { get; set; }
        /// <summary>Gets or sets the cost value name.</summary>
        public string CostValueName { get; set; }

        /// <summary>Gets or sets the param1 name.</summary>
        public string Param1Name { get; set; }
        /// <summary>Gets or sets the param1 value name.</summary>
        public string Param1ValueName { get; set; }

        /// <summary>Gets or sets the param2 name.</summary>
        public string Param2Name { get; set; }
        /// <summary>Gets or sets the param2 value name.</summary>
        public string Param2ValueName { get; set; }

        /// <summary>Gets or sets the upgrade name.</summary>
        public string UpgradeName { get; set; }

        /// <summary>Gets whether this object has subtype.</summary>
        public bool HasSubtype
        {
            get { return SubtypeID >= 0; }
        }

        /// <summary>Gets whether this object has cost table.</summary>
        public bool HasCostTable
        {
            get { return CostTableID > 0; }
        }

        /// <summary>Gets whether this object has param1.</summary>
        public bool HasParam1
        {
            get
            {
                return Param1ID >= 0 &&
                       Param1ID < NoParameter;
            }
        }

        /// <summary>Gets whether this object has param2.</summary>
        public bool HasParam2
        {
            get
            {
                return Param2ID >= 0 &&
                       Param2ID < NoParameter;
            }
        }

        /// <summary>Gets whether this object has upgrade.</summary>
        public bool HasUpgrade
        {
            get { return UpgradeID >= 0; }
        }

        /// <summary>Gets whether the guaranteed condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsGuaranteed
        {
            get { return ChanceAppear == 100; }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get { return GetValidationErrors().Count == 0; }
        }

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>UTIItemProperty</c>.</summary>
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

        /// <summary>Initializes a new instance of <c>UTIItemProperty</c>.</summary>
        /// <param name="propertyID">The property id value.</param>
        /// <param name="subtypeID">The subtype id value.</param>
        /// <param name="costTableID">The cost table id value.</param>
        /// <param name="costValueID">The cost value id value.</param>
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

        /// <summary>Initializes a new instance of <c>UTIItemProperty</c>.</summary>
        /// <param name="selection">The selection value.</param>
        public UTIItemProperty(ItemPropertySelection selection)
            : this(selection, DefaultChance)
        {
        }

        /// <summary>Initializes a new instance of <c>UTIItemProperty</c>.</summary>
        /// <param name="selection">The selection value.</param>
        /// <param name="chanceAppear">The chance appear value.</param>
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

        /// <summary>Loads selection.</summary>
        /// <param name="selection">The selection value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: selection.</exception>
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

        /// <summary>Gets selection.</summary>
        /// <returns>The value of <c>selection</c>.</returns>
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

        /// <summary>Sets param1.</summary>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        public void SetParam1(int parameterID, int valueID)
        {
            ValidateParameter(parameterID, valueID);

            Param1ID = parameterID;
            Param1ValueID = valueID;
        }

        /// <summary>Sets param2.</summary>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        public void SetParam2(int parameterID, int valueID)
        {
            ValidateParameter(parameterID, valueID);

            Param2ID = parameterID;
            Param2ValueID = valueID;
        }

        /// <summary>Clears param1.</summary>
        public void ClearParam1()
        {
            Param1ID = NoParameter;
            Param1ValueID = 0;

            Param1Name = String.Empty;
            Param1ValueName = String.Empty;
        }

        /// <summary>Clears param2.</summary>
        public void ClearParam2()
        {
            Param2ID = NoSelection;
            Param2ValueID = NoSelection;

            Param2Name = String.Empty;
            Param2ValueName = String.Empty;
        }

        /// <summary>Clears parameters.</summary>
        public void ClearParameters()
        {
            ClearParam1();
            ClearParam2();
        }

        /// <summary>Validates parameter.</summary>
        /// <param name="parameterID">The parameter id value.</param>
        /// <param name="valueID">The value id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: parameterID; valueID.</exception>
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

        /// <summary>Sets upgrade.</summary>
        /// <param name="upgradeID">The upgrade id value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: upgradeID.</exception>
        public void SetUpgrade(int upgradeID)
        {
            if (upgradeID < 0 || upgradeID > Byte.MaxValue)
                throw new ArgumentOutOfRangeException("upgradeID");

            UpgradeID = upgradeID;
        }

        /// <summary>Clears upgrade.</summary>
        public void ClearUpgrade()
        {
            UpgradeID = NoSelection;
            UpgradeName = String.Empty;
        }

        #endregion

        #region Chance System

        /// <summary>Sets chance.</summary>
        /// <param name="chance">The chance value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: chance.</exception>
        public void SetChance(int chance)
        {
            if (chance < 0 || chance > 100)
                throw new ArgumentOutOfRangeException("chance");

            ChanceAppear = chance;
        }

        /// <summary>Sets guaranteed.</summary>
        public void SetGuaranteed()
        {
            ChanceAppear = 100;
        }

        /// <summary>Sets disabled.</summary>
        public void SetDisabled()
        {
            ChanceAppear = 0;
        }

        #endregion

        #region Validation System

        /// <summary>Gets validation errors.</summary>
        /// <returns>The value of <c>errors</c>.</returns>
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

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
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

        /// <summary>Builds gff structure.</summary>
        /// <returns>The value of <c>structure</c>.</returns>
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

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(UTIItemProperty)MemberwiseClone()</c>.</returns>
        public UTIItemProperty Clone()
        {
            return (UTIItemProperty)MemberwiseClone();
        }

        /// <summary>Performs the matches operation.</summary>
        /// <param name="property">The property value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Gets information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public override string ToString()
        {
            if (!String.IsNullOrEmpty(PropertyName))
                return PropertyName;

            return "Item Property " + PropertyID.ToString();
        }

        #endregion
    }
}