// Odyssey SDK: ItemPropertySelection.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    /// <summary>Provides item property selection functionality in the Odyssey.Classes.Systems.Editor.ItemProperties namespace.</summary>
    public sealed class ItemPropertySelection
    {
        #region Constructors

        /// <summary>Initializes a new instance of <c>ItemPropertySelection</c>.</summary>
        public ItemPropertySelection()
        {
            PropertyID = -1;
            SubtypeID = 0;
            CostTableID = 0;
            CostTableValue = 0;
            Param1ID = -1;
            Param1Value = 0;
            Param2ID = -1;
            Param2Value = 0;
            UpgradeID = -1;

            PropertyName = string.Empty;
            SubtypeName = string.Empty;
            CostTableName = string.Empty;
            CostValueName = string.Empty;
            Param1Name = string.Empty;
            Param2Name = string.Empty;
            UpgradeName = string.Empty;
        }

        #endregion

        #region Public Properties

        /// <summary>Gets or sets the property id.</summary>
        public int PropertyID { get; set; }

        /// <summary>Gets or sets the subtype id.</summary>
        public int SubtypeID { get; set; }

        /// <summary>Gets or sets the cost table id.</summary>
        public int CostTableID { get; set; }

        /// <summary>Gets or sets the cost table value.</summary>
        public int CostTableValue { get; set; }

        /// <summary>Gets or sets the param1 id.</summary>
        public int Param1ID { get; set; }

        /// <summary>Gets or sets the param1 value.</summary>
        public int Param1Value { get; set; }

        /// <summary>Gets or sets the param2 id.</summary>
        public int Param2ID { get; set; }

        /// <summary>Gets or sets the param2 value.</summary>
        public int Param2Value { get; set; }

        /// <summary>Gets or sets the upgrade id.</summary>
        public int UpgradeID { get; set; }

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

        /// <summary>Gets or sets the param2 name.</summary>
        public string Param2Name { get; set; }

        /// <summary>Gets or sets the upgrade name.</summary>
        public string UpgradeName { get; set; }

        /// <summary>Gets whether this object has property.</summary>
        public bool HasProperty
        {
            get { return PropertyID >= 0; }
        }

        /// <summary>Gets whether this object has cost table.</summary>
        public bool HasCostTable
        {
            get { return CostTableID > 0; }
        }

        /// <summary>Gets whether this object has param1.</summary>
        public bool HasParam1
        {
            get { return Param1ID >= 0; }
        }

        /// <summary>Gets whether this object has param2.</summary>
        public bool HasParam2
        {
            get { return Param2ID >= 0; }
        }

        /// <summary>Gets whether this object has upgrade.</summary>
        public bool HasUpgrade
        {
            get { return UpgradeID >= 0; }
        }

        #endregion

        #region Public Methods

        /// <summary>Clones the current object.</summary>
        /// <returns>The value of <c>(ItemPropertySelection)MemberwiseClone()</c>.</returns>
        public ItemPropertySelection Clone()
        {
            return (ItemPropertySelection)MemberwiseClone();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>information.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder information = new StringBuilder();

            information.AppendLine(
                "Property ID: " + PropertyID);

            information.AppendLine(
                "Property Name: " + PropertyName);

            information.AppendLine(
                "Subtype ID: " + SubtypeID);

            information.AppendLine(
                "Subtype Name: " + SubtypeName);

            information.AppendLine(
                "Cost Table ID: " + CostTableID);

            information.AppendLine(
                "Cost Table Name: " + CostTableName);

            information.AppendLine(
                "Cost Table Value: " + CostTableValue);

            information.AppendLine(
                "Cost Value Name: " + CostValueName);

            information.AppendLine(
                "Parameter 1 ID: " + Param1ID);

            information.AppendLine(
                "Parameter 1 Value: " + Param1Value);

            information.AppendLine(
                "Parameter 1 Name: " + Param1Name);

            information.AppendLine(
                "Parameter 2 ID: " + Param2ID);

            information.AppendLine(
                "Parameter 2 Value: " + Param2Value);

            information.AppendLine(
                "Parameter 2 Name: " + Param2Name);

            information.AppendLine(
                "Upgrade ID: " + UpgradeID);

            information.AppendLine(
                "Upgrade Name: " + UpgradeName);

            return information.ToString();
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>PropertyName</c>.</returns>
        public override string ToString()
        {
            return PropertyName;
        }

        #endregion
    }
}