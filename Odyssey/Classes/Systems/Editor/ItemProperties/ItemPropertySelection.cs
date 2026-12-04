using System;
using System.Text;

namespace Odyssey.Classes.Systems.Editor.ItemProperties
{
    public sealed class ItemPropertySelection
    {
        #region Constructors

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

        public int PropertyID { get; set; }

        public int SubtypeID { get; set; }

        public int CostTableID { get; set; }

        public int CostTableValue { get; set; }

        public int Param1ID { get; set; }

        public int Param1Value { get; set; }

        public int Param2ID { get; set; }

        public int Param2Value { get; set; }

        public int UpgradeID { get; set; }

        public string PropertyName { get; set; }

        public string SubtypeName { get; set; }

        public string CostTableName { get; set; }

        public string CostValueName { get; set; }

        public string Param1Name { get; set; }

        public string Param2Name { get; set; }

        public string UpgradeName { get; set; }

        public bool HasProperty
        {
            get { return PropertyID >= 0; }
        }

        public bool HasCostTable
        {
            get { return CostTableID > 0; }
        }

        public bool HasParam1
        {
            get { return Param1ID >= 0; }
        }

        public bool HasParam2
        {
            get { return Param2ID >= 0; }
        }

        public bool HasUpgrade
        {
            get { return UpgradeID >= 0; }
        }

        #endregion

        #region Public Methods

        public ItemPropertySelection Clone()
        {
            return (ItemPropertySelection)MemberwiseClone();
        }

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

        public override string ToString()
        {
            return PropertyName;
        }

        #endregion
    }
}