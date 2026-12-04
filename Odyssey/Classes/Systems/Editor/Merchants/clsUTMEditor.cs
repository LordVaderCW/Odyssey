
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;

using Odyssey.Classes.Global.Shared;
using Odyssey.Classes.Systems.FileFormats;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.ItemSystem.Inventory;
using Odyssey.Classes.Systems.Editor.Inventory;

namespace Odyssey.Classes.Systems.Editor.Merchants
{
    public sealed class clsUTMEditor
    {
        #region Constants

        public const string ResourceExtension = ".utm";
        public const string ResourceSignature = "UTM";

        public const int MaximumResRefLength = 16;
        public const int DefaultLanguageID = 0;

        #endregion

        #region Fields

        private readonly clsUTM _utm;
        private readonly clsDialogTlk _dialogTlk;
        private readonly int _kotorVersionIndex;

        private readonly Dictionary<string, object> _values =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly Dictionary<string, object> _originalValues =
            new Dictionary<string, object>(
                StringComparer.Ordinal);

        private readonly List<InventoryItem> _inventory =
            new List<InventoryItem>();

        private readonly List<InventoryItem> _originalInventory =
            new List<InventoryItem>();

        private string _editingFilePath = String.Empty;

        private bool _isDirectEdit;
        private bool _inventoryModified;
        private bool _nameModified;

        private int _nameLang;
        private int _originalNameLang;

        #endregion

        #region Events

        public event EventHandler MerchantChanged;
        public event EventHandler MerchantLoaded;
        public event EventHandler MerchantSaved;

        public event EventHandler InventoryChanged;
        public event EventHandler PricingChanged;
        public event EventHandler TradeModeChanged;

        public event EventHandler ChangesApplied;
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        public clsUTMEditor(int kotorVersionIndex)
            : this(
                new clsUTM(kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex)
            : this(
                utm,
                kotorVersionIndex,
                null,
                false,
                String.Empty)
        {
        }

        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                utm,
                kotorVersionIndex,
                dialogTlk,
                false,
                String.Empty)
        {
        }

        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            bool isDirectEdit,
            string editingPath)
            : this(
                utm,
                kotorVersionIndex,
                null,
                isDirectEdit,
                editingPath)
        {
        }

        public clsUTMEditor(
            clsUTM utm,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk,
            bool isDirectEdit,
            string editingPath)
        {
            if (utm == null)
                throw new ArgumentNullException("utm");

            if (kotorVersionIndex != 0 &&
                kotorVersionIndex != 1)
            {
                throw new ArgumentOutOfRangeException(
                    "kotorVersionIndex");
            }

            if (isDirectEdit &&
                String.IsNullOrWhiteSpace(editingPath))
            {
                throw new ArgumentException(
                    "Direct editing requires a file path.",
                    "editingPath");
            }

            _utm = utm;
            _dialogTlk = dialogTlk;
            _kotorVersionIndex = kotorVersionIndex;
            _isDirectEdit = isDirectEdit;

            if (!String.IsNullOrWhiteSpace(editingPath))
                SetEditingFilePath(editingPath);

            Setup();
        }

        public clsUTMEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsUTM(filePath, kotorVersionIndex),
                kotorVersionIndex,
                null,
                true,
                filePath)
        {
        }

        public clsUTMEditor(
            string filePath,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTM(filePath, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk,
                true,
                filePath)
        {
        }

        public clsUTMEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsUTM(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        public clsUTMEditor(
            byte[] data,
            int kotorVersionIndex,
            clsDialogTlk dialogTlk)
            : this(
                new clsUTM(data, kotorVersionIndex),
                kotorVersionIndex,
                dialogTlk)
        {
        }

        public clsUTMEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsUTM(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        #endregion

        #region Resource Properties

        public clsUTM UTM
        {
            get { return _utm; }
        }

        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        public bool HasTalkTable
        {
            get { return _dialogTlk != null; }
        }

        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        public string GameName
        {
            get
            {
                return IsKotor1
                    ? "KotOR I"
                    : "KotOR II";
            }
        }

        #endregion

        #region Identity Properties

        public string LocalizedName
        {
            get
            {
                return GetValue<string>("LocName");
            }
            set
            {
                string text = value ?? String.Empty;

                if (LocalizedName == text)
                    return;

                _nameModified = true;

                SetValue("LocName", text);
            }
        }

        public string Name
        {
            get { return LocalizedName; }
            set { LocalizedName = value; }
        }

        public string Tag
        {
            get { return GetValue<string>("Tag"); }
            set
            {
                SetValue(
                    "Tag",
                    value ?? String.Empty);
            }
        }

        public string ResRef
        {
            get { return GetValue<string>("ResRef"); }
            set
            {
                SetValue(
                    "ResRef",
                    value ?? String.Empty);
            }
        }

        public string ResourceReference
        {
            get { return ResRef; }
            set { ResRef = value; }
        }

        public int ID
        {
            get { return GetValue<int>("ID"); }
            set { SetValue("ID", value); }
        }

        public string Comment
        {
            get { return GetValue<string>("Comment"); }
            set
            {
                SetValue(
                    "Comment",
                    value ?? String.Empty);
            }
        }

        public bool HasName
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    LocalizedName);
            }
        }

        public bool HasTag
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Tag);
            }
        }

        public bool HasResourceReference
        {
            get
            {
                return !String.IsNullOrWhiteSpace(ResRef);
            }
        }

        public bool HasComment
        {
            get
            {
                return !String.IsNullOrWhiteSpace(Comment);
            }
        }

        public string DisplayName
        {
            get
            {
                if (HasName)
                    return LocalizedName;

                if (HasTag)
                    return Tag;

                return ResRef;
            }
        }

        #endregion

        #region Trade Properties

        public int BuySellFlag
        {
            get
            {
                return GetValue<int>("BuySellFlag");
            }
            set
            {
                if (BuySellFlag == value)
                    return;

                SetValue("BuySellFlag", value);

                RaiseEvent(TradeModeChanged);
            }
        }

        public MerchantTradeMode TradeMode
        {
            get
            {
                return (MerchantTradeMode)BuySellFlag;
            }
            set
            {
                SetTradeMode(value);
            }
        }

        public bool CanBuy
        {
            get
            {
                return
                    (BuySellFlag &
                     (int)MerchantTradeMode.Buy) != 0;
            }
        }

        public bool CanSell
        {
            get
            {
                return
                    (BuySellFlag &
                     (int)MerchantTradeMode.Sell) != 0;
            }
        }

        public bool IsBuyOnly
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.Buy;
            }
        }

        public bool IsSellOnly
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.Sell;
            }
        }

        public bool IsBuyAndSell
        {
            get
            {
                return TradeMode ==
                    MerchantTradeMode.BuyAndSell;
            }
        }

        public bool IsTradeModeValid
        {
            get
            {
                return IsValidTradeMode(BuySellFlag);
            }
        }

        public string TradeModeName
        {
            get
            {
                return GetTradeModeName(TradeMode);
            }
        }

        #endregion

        #region Pricing Properties

        public int MarkUp
        {
            get
            {
                return GetValue<int>("MarkUp");
            }
            set
            {
                if (MarkUp == value)
                    return;

                SetValue("MarkUp", value);

                RaiseEvent(PricingChanged);
            }
        }

        public int MarkDown
        {
            get
            {
                return GetValue<int>("MarkDown");
            }
            set
            {
                if (MarkDown == value)
                    return;

                SetValue("MarkDown", value);

                RaiseEvent(PricingChanged);
            }
        }

        public decimal MarkUpMultiplier
        {
            get
            {
                return 1M + (MarkUp / 100M);
            }
        }

        public decimal MarkDownMultiplier
        {
            get
            {
                return 1M - (MarkDown / 100M);
            }
        }

        public bool HasMarkUp
        {
            get { return MarkUp != 0; }
        }

        public bool HasMarkDown
        {
            get { return MarkDown != 0; }
        }

        public bool HasDefaultPricing
        {
            get
            {
                return MarkUp == 0 &&
                       MarkDown == 0;
            }
        }

        #endregion

        #region Script Properties

        public string OnOpenStore
        {
            get
            {
                return GetValue<string>("OnOpenStore");
            }
            set
            {
                SetOnOpenStoreScript(value);
            }
        }

        public bool HasOnOpenStoreScript
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    OnOpenStore);
            }
        }

        #endregion

        #region Inventory Properties

        public bool HasInventoryList
        {
            get
            {
                return _utm.VerifyNodeExists("ItemList");
            }
        }

        public bool HasInventoryItems
        {
            get { return _inventory.Count > 0; }
        }

        public bool IsInventoryEmpty
        {
            get { return _inventory.Count == 0; }
        }

        public int InventoryEntryCount
        {
            get { return _inventory.Count; }
        }

        public int InventoryItemCount
        {
            get
            {
                int count = 0;

                foreach (InventoryItem item in _inventory)
                {
                    count = checked(
                        count + item.Quantity);
                }

                return count;
            }
        }

        public int DroppableItemCount
        {
            get
            {
                int count = 0;

                foreach (InventoryItem item in _inventory)
                {
                    if (item.Droppable)
                    {
                        count = checked(
                            count + item.Quantity);
                    }
                }

                return count;
            }
        }

        public int NonDroppableItemCount
        {
            get
            {
                return InventoryItemCount -
                       DroppableItemCount;
            }
        }

        public bool InventoryModified
        {
            get { return _inventoryModified; }
        }

        public IList<InventoryItem> Inventory
        {
            get
            {
                return GetInventoryItems().AsReadOnly();
            }
        }

        #endregion

        #region Localization Properties

        public int NameLang
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        public int NameLanguageID
        {
            get { return _nameLang; }
            set { SetNameLanguage(value); }
        }

        #endregion

        #region File Properties

        public string EditingFilePath
        {
            get { return _editingFilePath; }
        }

        public string EditingFileName
        {
            get
            {
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(_editingFilePath)
                    : String.Empty;
            }
        }

        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrWhiteSpace(
                    _editingFilePath);
            }
        }

        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                       File.Exists(_editingFilePath);
            }
        }

        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
        }

        public bool IsSaveGameMode
        {
            get { return _isDirectEdit; }
        }

        public string SuggestedFileName
        {
            get
            {
                return IsValidResRef(ResRef, false)
                    ? ResRef + ResourceExtension
                    : "merchant.utm";
            }
        }

        public bool CanSave
        {
            get
            {
                return HasEditingPath && IsValid;
            }
        }

        #endregion

        #region Change Tracking Properties

        public bool HasChanges
        {
            get
            {
                return _nameModified ||
                       _inventoryModified ||
                       _nameLang != _originalNameLang ||
                       GetModifiedFields().Length > 0;
            }
        }

        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        #endregion

        #region Internal Value Management

        private T GetValue<T>(string fieldName)
        {
            object value;

            if (!_values.TryGetValue(
                fieldName,
                out value))
            {
                return default(T);
            }

            if (value == null)
                return default(T);

            return (T)value;
        }

        private void SetValue(
            string fieldName,
            object value)
        {
            object currentValue;

            if (_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                if (Object.Equals(
                    currentValue,
                    value))
                {
                    return;
                }
            }

            _values[fieldName] = value;

            RaiseEvent(MerchantChanged);
        }

        private object ReadNode(string fieldName)
        {
            if (!_utm.VerifyNodeExists(fieldName))
                return null;

            return _utm.GetNodeValue(fieldName);
        }

        private string ReadString(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToString(
                    value,
                    CultureInfo.InvariantCulture)
                : String.Empty;
        }

        private int ReadInteger(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null
                ? Convert.ToInt32(
                    value,
                    CultureInfo.InvariantCulture)
                : 0;
        }

        private bool ReadBoolean(string fieldName)
        {
            object value = ReadNode(fieldName);

            return value != null &&
                   Convert.ToBoolean(
                       value,
                       CultureInfo.InvariantCulture);
        }

        private string ReadLocalizedString(
            string fieldName)
        {
            GFFExoLocString value =
                ReadNode(fieldName) as GFFExoLocString;

            if (value == null)
                return String.Empty;

            long stringReference =
                Convert.ToInt64(value.StringRef);

            if (stringReference >= 0 &&
                stringReference <= Int32.MaxValue &&
                _dialogTlk != null)
            {
                return _dialogTlk.GetString(
                    (int)stringReference)
                    ?? String.Empty;
            }

            if (value.subStringArr != null &&
                value.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    value.subStringArr[0]
                    as GFFExoLocSubString;

                if (substring != null)
                    return substring.value ?? String.Empty;
            }

            return String.Empty;
        }

        private int ReadLanguageID(string fieldName)
        {
            GFFExoLocString value =
                ReadNode(fieldName) as GFFExoLocString;

            if (value != null &&
                value.subStringArr != null &&
                value.subStringArr.Length > 0)
            {
                GFFExoLocSubString substring =
                    value.subStringArr[0]
                    as GFFExoLocSubString;

                if (substring != null)
                    return Convert.ToInt32(
                        substring.StringID);
            }

            return DefaultLanguageID;
        }

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        #endregion

        #region Setup System

        public void Setup()
        {
            _values.Clear();

            _values["LocName"] =
                ReadLocalizedString("LocName");

            _values["Tag"] =
                ReadString("Tag");

            _values["ResRef"] =
                ReadString("ResRef");

            _values["OnOpenStore"] =
                ReadString("OnOpenStore");

            _values["BuySellFlag"] =
                ReadInteger("BuySellFlag");

            _values["ID"] =
                ReadInteger("ID");

            _values["MarkUp"] =
                ReadInteger("MarkUp");

            _values["MarkDown"] =
                ReadInteger("MarkDown");

            _values["Comment"] =
                ReadString("Comment");

            _nameLang = ReadLanguageID("LocName");

            LoadInventoryFromResource();

            CaptureOriginalValues();

            RaiseEvent(MerchantLoaded);
        }

        public void Reload()
        {
            Setup();
        }

        #endregion

        #region Identity System

        public void SetMerchantIdentity(
            string resourceReference,
            string name,
            string tag,
            int id)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid merchant resource reference.",
                    "resourceReference");
            }

            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ResRef = resourceReference;
            LocalizedName = name;
            Tag = tag;
            ID = id;
        }

        public void SetMerchantName(string name)
        {
            LocalizedName = name;
        }

        public void SetMerchantName(
            string name,
            int languageID)
        {
            SetNameLanguage(languageID);

            _nameModified = true;

            LocalizedName = name;

            RaiseEvent(MerchantChanged);
        }

        public void SetMerchantID(int id)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException("id");

            ID = id;
        }

        public void SetResourceReference(
            string resourceReference)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid merchant resource reference.",
                    "resourceReference");
            }

            ResRef = resourceReference;
        }

        public void ClearComment()
        {
            Comment = String.Empty;
        }

        #endregion

        #region Trade System

        public static bool IsValidTradeMode(int value)
        {
            return value >= 1 && value <= 3;
        }

        public static MerchantTradeMode[] GetTradeModes()
        {
            return new MerchantTradeMode[]
            {
                MerchantTradeMode.Buy,
                MerchantTradeMode.Sell,
                MerchantTradeMode.BuyAndSell
            };
        }

        public static string[] GetTradeModeNames()
        {
            return new string[]
            {
                "Buy Only",
                "Sell Only",
                "Buy and Sell"
            };
        }

        public static string GetTradeModeName(
            MerchantTradeMode tradeMode)
        {
            switch (tradeMode)
            {
                case MerchantTradeMode.Buy:
                    return "Buy Only";

                case MerchantTradeMode.Sell:
                    return "Sell Only";

                case MerchantTradeMode.BuyAndSell:
                    return "Buy and Sell";

                case MerchantTradeMode.None:
                    return "None";

                default:
                    return "Unknown";
            }
        }

        public void SetTradeMode(
            MerchantTradeMode tradeMode)
        {
            if (!IsValidTradeMode((int)tradeMode))
            {
                throw new ArgumentOutOfRangeException(
                    "tradeMode");
            }

            BuySellFlag = (int)tradeMode;
        }

        public void SetTradeMode(int tradeMode)
        {
            SetTradeMode(
                (MerchantTradeMode)tradeMode);
        }

        public void SetBuyOnly()
        {
            SetTradeMode(MerchantTradeMode.Buy);
        }

        public void SetSellOnly()
        {
            SetTradeMode(MerchantTradeMode.Sell);
        }

        public void SetBuyAndSell()
        {
            SetTradeMode(
                MerchantTradeMode.BuyAndSell);
        }

        public void ConfigureTrading(
            bool canBuy,
            bool canSell)
        {
            if (!canBuy && !canSell)
            {
                throw new ArgumentException(
                    "At least one trade operation must be enabled.");
            }

            MerchantTradeMode mode =
                MerchantTradeMode.None;

            if (canBuy)
                mode |= MerchantTradeMode.Buy;

            if (canSell)
                mode |= MerchantTradeMode.Sell;

            SetTradeMode(mode);
        }

        public int GetTradeModeIndex()
        {
            return IsTradeModeValid
                ? BuySellFlag - 1
                : -1;
        }

        public void SetTradeModeIndex(int index)
        {
            if (index < 0 || index > 2)
                throw new ArgumentOutOfRangeException("index");

            SetTradeMode(index + 1);
        }

        #endregion

        #region Pricing System

        public void ConfigurePricing(
            int markUp,
            int markDown)
        {
            ValidatePricingPercentage(
                markUp,
                "markUp");

            ValidatePricingPercentage(
                markDown,
                "markDown");

            MarkUp = markUp;
            MarkDown = markDown;
        }

        public void SetMarkUp(int percentage)
        {
            ValidatePricingPercentage(
                percentage,
                "percentage");

            MarkUp = percentage;
        }

        public void SetMarkDown(int percentage)
        {
            ValidatePricingPercentage(
                percentage,
                "percentage");

            MarkDown = percentage;
        }

        public void ResetPricing()
        {
            ConfigurePricing(0, 0);
        }

        public void CopyPricingFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            ConfigurePricing(
                source.MarkUp,
                source.MarkDown);
        }

        private static void ValidatePricingPercentage(
            int percentage,
            string parameterName)
        {
            if (percentage < 0)
            {
                throw new ArgumentOutOfRangeException(
                    parameterName);
            }
        }

        private static void ValidateBasePrice(
            int basePrice)
        {
            if (basePrice < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "basePrice");
            }
        }

        private static int ConvertCalculatedPrice(
            decimal value)
        {
            if (value < 0M)
                value = 0M;

            if (value > Int32.MaxValue)
                throw new OverflowException(
                    "The calculated price exceeds Int32.");

            return Decimal.ToInt32(
                Decimal.Round(
                    value,
                    0,
                    MidpointRounding.AwayFromZero));
        }

        public int CalculateMerchantSellPrice(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            return ConvertCalculatedPrice(
                basePrice * MarkUpMultiplier);
        }

        public int CalculateMerchantBuyPrice(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            return ConvertCalculatedPrice(
                basePrice * MarkDownMultiplier);
        }

        public int CalculatePlayerPurchasePrice(
            int basePrice)
        {
            return CalculateMerchantSellPrice(
                basePrice);
        }

        public int CalculatePlayerSalePrice(
            int basePrice)
        {
            return CalculateMerchantBuyPrice(
                basePrice);
        }

        public int CalculatePurchaseTotal(
            int basePrice,
            int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            return checked(
                CalculatePlayerPurchasePrice(basePrice) *
                quantity);
        }

        public int CalculateSaleTotal(
            int basePrice,
            int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            return checked(
                CalculatePlayerSalePrice(basePrice) *
                quantity);
        }

        public int CalculatePriceDifference(
            int basePrice)
        {
            return checked(
                CalculateMerchantSellPrice(basePrice) -
                CalculateMerchantBuyPrice(basePrice));
        }

        public decimal CalculatePriceDifferencePercentage(
            int basePrice)
        {
            ValidateBasePrice(basePrice);

            if (basePrice == 0)
                return 0M;

            return
                (CalculatePriceDifference(basePrice) /
                 (decimal)basePrice) * 100M;
        }

        public string GetPriceComparison(
            int basePrice)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Base Price: " + basePrice);

            builder.AppendLine(
                "Mark Up: " + MarkUp + "%");

            builder.AppendLine(
                "Mark Down: " + MarkDown + "%");

            builder.AppendLine(
                "Merchant Selling Price: " +
                CalculateMerchantSellPrice(basePrice));

            builder.AppendLine(
                "Merchant Buying Price: " +
                CalculateMerchantBuyPrice(basePrice));

            builder.AppendLine(
                "Price Difference: " +
                CalculatePriceDifference(basePrice));

            return builder.ToString();
        }

        #endregion

        #region Script System

        public void SetOnOpenStoreScript(
            string resourceReference)
        {
            resourceReference =
                resourceReference ?? String.Empty;

            if (!IsValidResRef(
                resourceReference,
                true))
            {
                throw new ArgumentException(
                    "Invalid script resource reference.",
                    "resourceReference");
            }

            SetValue(
                "OnOpenStore",
                resourceReference);
        }

        public string GetOnOpenStoreScript()
        {
            return OnOpenStore;
        }

        public void ClearOnOpenStoreScript()
        {
            OnOpenStore = String.Empty;
        }

        public string[] GetAssignedScriptReferences()
        {
            if (!HasOnOpenStoreScript)
                return new string[0];

            return new string[]
            {
                OnOpenStore
            };
        }

        public string GetScriptFileName(bool compiled)
        {
            if (!HasOnOpenStoreScript)
                return String.Empty;

            if (!IsValidResRef(OnOpenStore, false))
            {
                throw new InvalidDataException(
                    "Invalid script resource reference.");
            }

            return OnOpenStore +
                (compiled ? ".ncs" : ".nss");
        }

        public string GetScriptFilePath(
            string directory,
            bool compiled)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentNullException("directory");

            string fileName =
                GetScriptFileName(compiled);

            if (String.IsNullOrEmpty(fileName))
                return String.Empty;

            return Path.Combine(
                directory,
                fileName);
        }

        public bool ScriptFileExists(
            string directory,
            bool compiled)
        {
            return File.Exists(
                GetScriptFilePath(
                    directory,
                    compiled));
        }

        public void CopyScriptFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            OnOpenStore = source.OnOpenStore;
        }

        #endregion

        #region Inventory Loading System

        private static InventoryItem CopyInventoryItem(
            InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return item.Clone();
        }

        private void LoadInventoryFromResource()
        {
            _inventory.Clear();

            if (!_utm.VerifyNodeExists("ItemList"))
                return;

            int count =
                _utm.GetListItemCount("ItemList");

            for (int i = 0; i < count; i++)
            {
                string path = String.Format(
                    CultureInfo.InvariantCulture,
                    "ItemList({0}).",
                    i);

                string resourceReference =
                    ReadString(
                        path + "InventoryRes");

                bool droppable =
                    !_utm.VerifyNodeExists(
                        path + "Dropable") ||
                    ReadBoolean(
                        path + "Dropable");

                AddInventoryItemInternal(
                    resourceReference,
                    1,
                    droppable);
            }
        }

        private void AddInventoryItemInternal(
            string resourceReference,
            int quantity,
            bool droppable)
        {
            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    item.Quantity = checked(
                        item.Quantity + quantity);

                    return;
                }
            }

            InventoryItem newItem =
                new InventoryItem();

            newItem.ResRef = resourceReference;
            newItem.Quantity = quantity;
            newItem.Droppable = droppable;

            _inventory.Add(newItem);
        }

        private void NotifyInventoryChanged()
        {
            _inventoryModified = true;

            RaiseEvent(InventoryChanged);
            RaiseEvent(MerchantChanged);
        }

        #endregion

        #region Inventory Query System

        public List<InventoryItem> GetInventoryItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                result.Add(
                    CopyInventoryItem(item));
            }

            return result;
        }

        public InventoryItem GetInventoryItem(
            int index)
        {
            return CopyInventoryItem(
                _inventory[index]);
        }

        public int FindInventoryItem(
            string resourceReference,
            bool droppable)
        {
            for (int i = 0; i < _inventory.Count; i++)
            {
                InventoryItem item =
                    _inventory[i];

                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool ContainsInventoryItem(
            string resourceReference)
        {
            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public int GetInventoryQuantity(
            string resourceReference)
        {
            int quantity = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    quantity = checked(
                        quantity + item.Quantity);
                }
            }

            return quantity;
        }

        public int GetInventoryQuantity(
            string resourceReference,
            bool droppable)
        {
            int quantity = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase) &&
                    item.Droppable == droppable)
                {
                    quantity = checked(
                        quantity + item.Quantity);
                }
            }

            return quantity;
        }

        public InventoryItem[] SearchInventory(
            string searchText)
        {
            searchText =
                searchText ?? String.Empty;

            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (item.ResRef.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(
                        CopyInventoryItem(item));
                }
            }

            return result.ToArray();
        }

        public InventoryItem[] GetDroppableItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (item.Droppable)
                    result.Add(CopyInventoryItem(item));
            }

            return result.ToArray();
        }

        public InventoryItem[] GetNonDroppableItems()
        {
            List<InventoryItem> result =
                new List<InventoryItem>();

            foreach (InventoryItem item in _inventory)
            {
                if (!item.Droppable)
                    result.Add(CopyInventoryItem(item));
            }

            return result.ToArray();
        }

        public string[] GetInventoryResourceReferences()
        {
            HashSet<string> references =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (InventoryItem item in _inventory)
                references.Add(item.ResRef);

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            Array.Sort(
                result,
                StringComparer.OrdinalIgnoreCase);

            return result;
        }

        #endregion

        #region Inventory Management System

        public void AddInventoryItem(
            string resourceReference)
        {
            AddInventoryItem(
                resourceReference,
                1,
                true);
        }

        public void AddInventoryItem(
            string resourceReference,
            int quantity)
        {
            AddInventoryItem(
                resourceReference,
                quantity,
                true);
        }

        public void AddInventoryItem(
            string resourceReference,
            int quantity,
            bool droppable)
        {
            if (!IsValidResRef(
                resourceReference,
                false))
            {
                throw new ArgumentException(
                    "Invalid inventory resource reference.",
                    "resourceReference");
            }

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            ValidateInventoryCapacity(
                (long)InventoryItemCount + quantity);

            AddInventoryItemInternal(
                resourceReference,
                quantity,
                droppable);

            NotifyInventoryChanged();
        }

        public void AddInventoryItem(
            InventoryItem item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            AddInventoryItem(
                item.ResRef,
                item.Quantity,
                item.Droppable);
        }

        private static void ValidateInventoryCapacity(
            long quantity)
        {
            if (quantity < 0 ||
                quantity > UInt16.MaxValue + 1L)
            {
                throw new InvalidOperationException(
                    "Inventory position range exceeded.");
            }
        }

        public void SetInventoryQuantity(
            int index,
            int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            InventoryItem item =
                _inventory[index];

            long total =
                (long)InventoryItemCount -
                item.Quantity +
                quantity;

            ValidateInventoryCapacity(total);

            if (item.Quantity == quantity)
                return;

            item.Quantity = quantity;

            NotifyInventoryChanged();
        }

        public void SetInventoryItemDroppable(
            int index,
            bool droppable)
        {
            InventoryItem item =
                _inventory[index];

            if (item.Droppable == droppable)
                return;

            item.Droppable = droppable;

            NotifyInventoryChanged();
        }

        public void SetAllInventoryItemsDroppable(
            bool droppable)
        {
            bool changed = false;

            foreach (InventoryItem item in _inventory)
            {
                if (item.Droppable == droppable)
                    continue;

                item.Droppable = droppable;
                changed = true;
            }

            if (changed)
                NotifyInventoryChanged();
        }

        public void RemoveInventoryItemAt(int index)
        {
            _inventory.RemoveAt(index);

            NotifyInventoryChanged();
        }

        public bool RemoveInventoryItem(
            string resourceReference,
            bool droppable)
        {
            int index = FindInventoryItem(
                resourceReference,
                droppable);

            if (index < 0)
                return false;

            RemoveInventoryItemAt(index);

            return true;
        }

        public int RemoveInventoryItems(
            string resourceReference)
        {
            int removed = _inventory.RemoveAll(
                delegate(InventoryItem item)
                {
                    return String.Equals(
                        item.ResRef,
                        resourceReference,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (removed > 0)
                NotifyInventoryChanged();

            return removed;
        }

        public int RemoveInventoryQuantity(
            string resourceReference,
            int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(
                    "quantity");

            int remaining = quantity;

            for (int i = _inventory.Count - 1;
                 i >= 0 && remaining > 0;
                 i--)
            {
                InventoryItem item =
                    _inventory[i];

                if (!String.Equals(
                    item.ResRef,
                    resourceReference,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int removed = Math.Min(
                    remaining,
                    item.Quantity);

                item.Quantity -= removed;
                remaining -= removed;

                if (item.Quantity == 0)
                    _inventory.RemoveAt(i);
            }

            int totalRemoved =
                quantity - remaining;

            if (totalRemoved > 0)
                NotifyInventoryChanged();

            return totalRemoved;
        }

        public void MoveInventoryItem(
            int sourceIndex,
            int destinationIndex)
        {
            if (sourceIndex < 0 ||
                sourceIndex >= _inventory.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "sourceIndex");
            }

            if (destinationIndex < 0 ||
                destinationIndex >= _inventory.Count)
            {
                throw new ArgumentOutOfRangeException(
                    "destinationIndex");
            }

            if (sourceIndex == destinationIndex)
                return;

            InventoryItem item =
                _inventory[sourceIndex];

            _inventory.RemoveAt(sourceIndex);
            _inventory.Insert(destinationIndex, item);

            NotifyInventoryChanged();
        }

        public void SortInventoryByResourceReference(
            bool ascending)
        {
            _inventory.Sort(
                delegate(
                    InventoryItem first,
                    InventoryItem second)
                {
                    int comparison =
                        StringComparer.OrdinalIgnoreCase.Compare(
                            first.ResRef,
                            second.ResRef);

                    return ascending
                        ? comparison
                        : -comparison;
                });

            NotifyInventoryChanged();
        }

        public void SortInventoryByQuantity(
            bool ascending)
        {
            _inventory.Sort(
                delegate(
                    InventoryItem first,
                    InventoryItem second)
                {
                    int comparison =
                        first.Quantity.CompareTo(
                            second.Quantity);

                    return ascending
                        ? comparison
                        : -comparison;
                });

            NotifyInventoryChanged();
        }

        public void ConsolidateInventory()
        {
            List<InventoryItem> items =
                GetInventoryItems();

            _inventory.Clear();

            foreach (InventoryItem item in items)
            {
                AddInventoryItemInternal(
                    item.ResRef,
                    item.Quantity,
                    item.Droppable);
            }

            NotifyInventoryChanged();
        }

        public void ClearInventory()
        {
            if (_inventory.Count == 0)
                return;

            _inventory.Clear();

            NotifyInventoryChanged();
        }

        public void SetInventoryItems(
            IEnumerable<InventoryItem> items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            List<InventoryItem> replacement =
                new List<InventoryItem>();

            long total = 0;

            foreach (InventoryItem item in items)
            {
                if (item == null)
                    throw new ArgumentException(
                        "The inventory contains a null item.",
                        "items");

                if (!IsValidResRef(item.ResRef, false))
                    throw new ArgumentException(
                        "Invalid inventory resource reference.",
                        "items");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Invalid inventory quantity.",
                        "items");

                total += item.Quantity;

                ValidateInventoryCapacity(total);

                replacement.Add(
                    CopyInventoryItem(item));
            }

            _inventory.Clear();
            _inventory.AddRange(replacement);

            NotifyInventoryChanged();
        }

        public void CopyInventoryFrom(
            clsUTMEditor source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            SetInventoryItems(
                source.GetInventoryItems());
        }

        public void ResetInventory()
        {
            _inventory.Clear();

            foreach (InventoryItem item
                     in _originalInventory)
            {
                _inventory.Add(
                    CopyInventoryItem(item));
            }

            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(MerchantChanged);
        }

        #endregion

        #region Inventory Valuation System

        public long CalculateInventoryBaseValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                ValidateBasePrice(basePrice);

                total = checked(
                    total +
                    ((long)basePrice * item.Quantity));
            }

            return total;
        }

        public long CalculateInventorySellValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                int sellPrice =
                    CalculateMerchantSellPrice(
                        basePrice);

                total = checked(
                    total +
                    ((long)sellPrice * item.Quantity));
            }

            return total;
        }

        public long CalculateInventoryBuyValue(
            Func<string, int> basePriceResolver)
        {
            if (basePriceResolver == null)
                throw new ArgumentNullException(
                    "basePriceResolver");

            long total = 0;

            foreach (InventoryItem item in _inventory)
            {
                int basePrice =
                    basePriceResolver(item.ResRef);

                int buyPrice =
                    CalculateMerchantBuyPrice(
                        basePrice);

                total = checked(
                    total +
                    ((long)buyPrice * item.Quantity));
            }

            return total;
        }

        #endregion

        #region Inventory Editor Integration

        public clsInventoryEditor CreateInventoryEditor()
        {
            clsInventoryEditor editor =
                new clsInventoryEditor(
                    _kotorVersionIndex);

            editor.ConfigureForPlaceableEditorUse();

            foreach (InventoryItem item in _inventory)
            {
                for (int i = 0; i < item.Quantity; i++)
                {
                    editor.AddPackItem(
                        item.ResRef,
                        item.Droppable);
                }
            }

            return editor;
        }

        public void ApplyInventoryEditor(
            clsInventoryEditor editor)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");

            List<InventoryItem> items =
                new List<InventoryItem>();

            foreach (InventoryItem item
                     in editor.GetPackItemsList())
            {
                items.Add(
                    CopyInventoryItem(item));
            }

            SetInventoryItems(items);
        }

        #endregion

        #region Localization System

        public void SetNameLanguage(int languageID)
        {
            if (languageID < 0)
                throw new ArgumentOutOfRangeException(
                    "languageID");

            if (_nameLang == languageID)
                return;

            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Apply or reset the pending localized name " +
                    "before changing its language.");
            }

            _nameLang = languageID;

            RaiseEvent(MerchantChanged);
        }

        public void ResetNameLanguage()
        {
            if (_nameModified)
            {
                throw new InvalidOperationException(
                    "Reset the pending name before resetting " +
                    "its language.");
            }

            SetNameLanguage(_originalNameLang);
        }

        #endregion

        #region Change Tracking System

        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            foreach (KeyValuePair<string, object> entry
                     in _values)
            {
                _originalValues.Add(
                    entry.Key,
                    entry.Value);
            }

            _originalInventory.Clear();

            foreach (InventoryItem item in _inventory)
            {
                _originalInventory.Add(
                    CopyInventoryItem(item));
            }

            _originalNameLang = _nameLang;

            _nameModified = false;
            _inventoryModified = false;
        }

        public bool IsFieldModified(string fieldName)
        {
            if (fieldName == "ItemList")
                return _inventoryModified;

            if (fieldName == "NameLanguageID")
                return _nameLang != _originalNameLang;

            if (fieldName == "LocName" && _nameModified)
                return true;

            object originalValue;
            object currentValue;

            if (!_originalValues.TryGetValue(
                fieldName,
                out originalValue))
            {
                return false;
            }

            if (!_values.TryGetValue(
                fieldName,
                out currentValue))
            {
                return false;
            }

            return !Object.Equals(
                originalValue,
                currentValue);
        }

        public string[] GetModifiedFields()
        {
            List<string> fields =
                new List<string>();

            foreach (string fieldName in _values.Keys)
            {
                if (IsFieldModified(fieldName))
                    fields.Add(fieldName);
            }

            if (_inventoryModified)
                fields.Add("ItemList");

            if (_nameLang != _originalNameLang)
                fields.Add("NameLanguageID");

            fields.Sort(StringComparer.Ordinal);

            return fields.ToArray();
        }

        public object GetOriginalFieldValue(
            string fieldName)
        {
            object value;

            if (!_originalValues.TryGetValue(
                fieldName,
                out value))
            {
                throw new KeyNotFoundException(
                    fieldName);
            }

            return value;
        }

        public void ResetField(string fieldName)
        {
            if (fieldName == "ItemList")
            {
                ResetInventory();
                return;
            }

            if (fieldName == "NameLanguageID")
            {
                ResetNameLanguage();
                return;
            }

            object originalValue =
                GetOriginalFieldValue(fieldName);

            _values[fieldName] = originalValue;

            if (fieldName == "LocName")
            {
                _nameModified = false;
                _nameLang = _originalNameLang;
            }

            if (fieldName == "MarkUp" ||
                fieldName == "MarkDown")
            {
                RaiseEvent(PricingChanged);
            }

            if (fieldName == "BuySellFlag")
                RaiseEvent(TradeModeChanged);

            RaiseEvent(MerchantChanged);
        }

        public void ResetChanges()
        {
            _values.Clear();

            foreach (KeyValuePair<string, object> entry
                     in _originalValues)
            {
                _values.Add(
                    entry.Key,
                    entry.Value);
            }

            _inventory.Clear();

            foreach (InventoryItem item
                     in _originalInventory)
            {
                _inventory.Add(
                    CopyInventoryItem(item));
            }

            _nameLang = _originalNameLang;

            _nameModified = false;
            _inventoryModified = false;

            RaiseEvent(InventoryChanged);
            RaiseEvent(PricingChanged);
            RaiseEvent(TradeModeChanged);
            RaiseEvent(ChangesReset);
            RaiseEvent(MerchantChanged);
        }

        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Validation System

        public static bool IsValidResRef(
            string value,
            bool allowEmpty)
        {
            if (String.IsNullOrEmpty(value))
                return allowEmpty;

            if (value.Length > MaximumResRefLength)
                return false;

            foreach (char character in value)
            {
                bool valid =
                    (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_';

                if (!valid)
                    return false;
            }

            return true;
        }

        public static string[] GetRequiredFieldNames()
        {
            return new string[]
            {
                "LocName",
                "Tag",
                "ResRef",
                "OnOpenStore",
                "BuySellFlag",
                "ID",
                "MarkUp",
                "MarkDown",
                "Comment"
            };
        }

        public bool HasGFFField(string fieldName)
        {
            return _utm.VerifyNodeExists(fieldName);
        }

        public string[] GetMissingFields()
        {
            List<string> fields =
                new List<string>();

            foreach (string fieldName
                     in GetRequiredFieldNames())
            {
                if (!HasGFFField(fieldName))
                    fields.Add(fieldName);
            }

            return fields.ToArray();
        }

        public bool HasCompleteStructure
        {
            get
            {
                return GetMissingFields().Length == 0;
            }
        }

        private void ValidateExistingFieldType(
            string fieldName,
            List<string> errors)
        {
            object originalValue =
                ReadNode(fieldName);

            if (originalValue == null)
                return;

            try
            {
                Convert.ChangeType(
                    _values[fieldName],
                    originalValue.GetType(),
                    CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                errors.Add(
                    fieldName +
                    " exceeds its GFF field range.");
            }
            catch (InvalidCastException)
            {
                errors.Add(
                    fieldName +
                    " is incompatible with its GFF field type.");
            }
            catch (FormatException)
            {
                errors.Add(
                    fieldName +
                    " contains an invalid value.");
            }
        }

        public string[] GetValidationErrors()
        {
            List<string> errors =
                new List<string>();

            if (!IsValidResRef(ResRef, false))
                errors.Add("Invalid merchant ResRef.");

            if (!IsTradeModeValid)
                errors.Add("Invalid BuySellFlag.");

            if (ID < 0)
                errors.Add("Merchant ID cannot be negative.");

            if (MarkUp < 0)
                errors.Add("MarkUp cannot be negative.");

            if (MarkDown < 0)
                errors.Add("MarkDown cannot be negative.");

            if (_nameLang < 0)
                errors.Add("Invalid name language ID.");

            if (!IsValidResRef(OnOpenStore, true))
                errors.Add("Invalid OnOpenStore script.");

            foreach (string fieldName
                     in GetMissingFields())
            {
                errors.Add(
                    "Missing GFF field: " +
                    fieldName);
            }

            foreach (string fieldName in _values.Keys)
            {
                if (fieldName == "LocName")
                    continue;

                if (!IsFieldModified(fieldName))
                    continue;

                ValidateExistingFieldType(
                    fieldName,
                    errors);
            }

            long inventoryCount = 0;

            foreach (InventoryItem item in _inventory)
            {
                if (!IsValidResRef(
                    item.ResRef,
                    false))
                {
                    errors.Add(
                        "Invalid inventory ResRef: " +
                        item.ResRef);
                }

                if (item.Quantity <= 0)
                {
                    errors.Add(
                        "Invalid inventory quantity: " +
                        item.ResRef);
                }

                inventoryCount += item.Quantity;
            }

            if (inventoryCount >
                UInt16.MaxValue + 1L)
            {
                errors.Add(
                    "Inventory position range exceeded.");
            }

            return errors.ToArray();
        }

        public string[] GetValidationWarnings()
        {
            List<string> warnings =
                new List<string>();

            if (!HasName)
                warnings.Add(
                    "The merchant has no resolved name.");

            if (!HasTag)
                warnings.Add(
                    "The merchant has no tag.");

            if (CanSell && IsInventoryEmpty)
                warnings.Add(
                    "The merchant can sell but has no stock.");

            if (MarkDown > 100)
                warnings.Add(
                    "MarkDown exceeds 100 percent.");

            if (!HasTalkTable)
                warnings.Add(
                    "External talk table references cannot be resolved.");

            if (NonDroppableItemCount > 0)
                warnings.Add(
                    "The inventory contains non-droppable items.");

            return warnings.ToArray();
        }

        public bool ValidateMerchant()
        {
            return GetValidationErrors().Length == 0;
        }

        public void Validate()
        {
            string[] errors =
                GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        public string GetValidationInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            string[] errors =
                GetValidationErrors();

            string[] warnings =
                GetValidationWarnings();

            builder.AppendLine(
                errors.Length == 0
                    ? "Validation successful."
                    : "Validation failed.");

            foreach (string error in errors)
                builder.AppendLine("ERROR: " + error);

            foreach (string warning in warnings)
                builder.AppendLine("WARNING: " + warning);

            return builder.ToString();
        }

        #endregion

        #region GFF Serialization System

        private void WriteModifiedField(
            string fieldName)
        {
            if (!IsFieldModified(fieldName))
                return;

            if (!_utm.VerifyNodeExists(fieldName))
            {
                throw new InvalidOperationException(
                    "Missing GFF field: " +
                    fieldName);
            }

            object value =
                _values[fieldName];

            object originalValue =
                _utm.GetNodeValue(fieldName);

            if (originalValue != null)
            {
                value = Convert.ChangeType(
                    value,
                    originalValue.GetType(),
                    CultureInfo.InvariantCulture);
            }

            _utm.SetNodeValue(
                fieldName,
                value);
        }

        private List<GFF_Struct> BuildInventoryStructures()
        {
            List<GFF_Struct> structures =
                new List<GFF_Struct>();

            int position = 0;

            foreach (InventoryItem item in _inventory)
            {
                for (int i = 0; i < item.Quantity; i++)
                {
                    GFF_Struct structure =
                        new GFF_Struct();

                    structure.type = position;
                    structure.fieldCount = 4;
                    structure.fields = new GFF_Field[4];

                    structure.fields[0] =
                        new GFF_Field(
                            GFFField.GFF_CResRef,
                            "InventoryRes",
                            item.ResRef);

                    structure.fields[1] =
                        new GFF_Field(
                            GFFField.GFF_word,
                            "Repos_PosX",
                            checked((ushort)position));

                    structure.fields[2] =
                        new GFF_Field(
                            GFFField.GFF_word,
                            "Repos_PosY",
                            (ushort)0);

                    structure.fields[3] =
                        new GFF_Field(
                            GFFField.GFF_byte,
                            "Dropable",
                            item.Droppable
                                ? (byte)1
                                : (byte)0);

                    structures.Add(structure);

                    position++;
                }
            }

            return structures;
        }

        private void WriteInventory()
        {
            if (!_inventoryModified)
                return;

            List<GFF_Struct> structures =
                BuildInventoryStructures();

            if (!_utm.VerifyNodeExists("ItemList"))
            {
                if (structures.Count == 0)
                    return;

                _utm.CreateList(
                    String.Empty,
                    "ItemList");
            }
            else
            {
                _utm.ClearListElements("ItemList");
            }

            foreach (GFF_Struct structure in structures)
            {
                _utm.AddListElement(
                    "ItemList",
                    structure);
            }
        }

        private void SetGFFNodeValues()
        {
            Validate();

            WriteModifiedField("Tag");
            WriteModifiedField("ResRef");
            WriteModifiedField("OnOpenStore");
            WriteModifiedField("BuySellFlag");
            WriteModifiedField("ID");

            // Corrects the original VB.NET omission.
            WriteModifiedField("MarkUp");
            WriteModifiedField("MarkDown");

            WriteModifiedField("Comment");

            if (_nameModified)
            {
                _utm.SetCExoLocStringNodeValue(
                    "LocName",
                    LocalizedName,
                    _nameLang);
            }

            WriteInventory();
        }

        public void ApplyChanges()
        {
            SetGFFNodeValues();

            CaptureOriginalValues();

            RaiseEvent(ChangesApplied);
        }

        public clsUTM BuildResource()
        {
            ApplyChanges();

            return _utm;
        }

        #endregion

        #region File Management System

        public void SetEditingFilePath(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath =
                Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utm extension.",
                    "filePath");
            }

            _editingFilePath = fullPath;
        }

        public void SetDirectEditMode(bool enabled)
        {
            if (enabled && !HasEditingPath)
            {
                throw new InvalidOperationException(
                    "Direct editing requires a file path.");
            }

            _isDirectEdit = enabled;
        }

        public void SetDirectEditMode(
            string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;
            _isDirectEdit = false;
        }

        #endregion

        #region Saving System

        public void Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No editing file path has been specified.");
            }

            Save(
                _editingFilePath,
                true);
        }

        public void Save(string filePath)
        {
            Save(
                filePath,
                true);
        }

        public void Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException("filePath");

            string fullPath =
                Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The file must have a .utm extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException(
                    directory);

            if (File.Exists(fullPath) && !overwrite)
            {
                throw new IOException(
                    "The destination file already exists.");
            }

            Validate();

            string temporaryPath =
                Path.Combine(
                    directory,
                    Guid.NewGuid().ToString("N") +
                    ResourceExtension);

            try
            {
                SetGFFNodeValues();

                _utm.WriteFile(
                    temporaryPath,
                    ResourceSignature);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The destination file already exists.");
                    }

                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }

                _editingFilePath = fullPath;

                CaptureOriginalValues();
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }

            RaiseEvent(MerchantSaved);
        }

        public void SaveAs(string filePath)
        {
            Save(
                filePath,
                false);
        }

        public void SaveAs(
            string filePath,
            bool overwrite)
        {
            Save(
                filePath,
                overwrite);
        }

        public string SaveToDirectory(
            string directory,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(directory))
                throw new ArgumentNullException("directory");

            string filePath =
                Path.Combine(
                    directory,
                    SuggestedFileName);

            Save(
                filePath,
                overwrite);

            return Path.GetFullPath(filePath);
        }

        #endregion

        #region Information System

        public string GetEditorTitle()
        {
            return "Merchant Editor - " + GameName;
        }

        public string GetEditorTitle(string name)
        {
            return "Merchant Editor - " + name;
        }

        public string GetTradeInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Trade Mode: " + TradeModeName);

            builder.AppendLine(
                "BuySellFlag: " + BuySellFlag);

            builder.AppendLine(
                "Can Buy: " + CanBuy);

            builder.AppendLine(
                "Can Sell: " + CanSell);

            return builder.ToString();
        }

        public string GetPricingInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Mark Up: " + MarkUp + "%");

            builder.AppendLine(
                "Mark Down: " + MarkDown + "%");

            builder.AppendLine(
                "Mark Up Multiplier: " +
                MarkUpMultiplier);

            builder.AppendLine(
                "Mark Down Multiplier: " +
                MarkDownMultiplier);

            return builder.ToString();
        }

        public string GetScriptInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "OnOpenStore: " +
                OnOpenStore);

            builder.AppendLine(
                "Has Script: " +
                HasOnOpenStoreScript);

            return builder.ToString();
        }

        public string GetInventoryInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Inventory Entries: " +
                InventoryEntryCount);

            builder.AppendLine(
                "Total Items: " +
                InventoryItemCount);

            builder.AppendLine(
                "Droppable Items: " +
                DroppableItemCount);

            builder.AppendLine(
                "Non-Droppable Items: " +
                NonDroppableItemCount);

            builder.AppendLine();

            foreach (InventoryItem item in _inventory)
            {
                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "{0} x{1} | Droppable: {2}",
                    item.ResRef,
                    item.Quantity,
                    item.Droppable);

                builder.AppendLine();
            }

            return builder.ToString();
        }

        public string GetInventoryValuationInformation(
            Func<string, int> basePriceResolver)
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Inventory Base Value: " +
                CalculateInventoryBaseValue(
                    basePriceResolver));

            builder.AppendLine(
                "Inventory Sell Value: " +
                CalculateInventorySellValue(
                    basePriceResolver));

            builder.AppendLine(
                "Inventory Buy Value: " +
                CalculateInventoryBuyValue(
                    basePriceResolver));

            return builder.ToString();
        }

        public string GetMerchantInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine("MERCHANT RESOURCE");
            builder.AppendLine("=================");

            builder.AppendLine(
                "Game: " + GameName);

            builder.AppendLine(
                "Name: " + LocalizedName);

            builder.AppendLine(
                "Tag: " + Tag);

            builder.AppendLine(
                "ResRef: " + ResRef);

            builder.AppendLine(
                "ID: " + ID);

            builder.AppendLine(
                "Language ID: " + NameLang);

            builder.AppendLine();
            builder.AppendLine("TRADE SETTINGS");
            builder.AppendLine(GetTradeInformation());

            builder.AppendLine("PRICING");
            builder.AppendLine(GetPricingInformation());

            builder.AppendLine("EVENT SCRIPTS");
            builder.AppendLine(GetScriptInformation());

            builder.AppendLine("INVENTORY");
            builder.AppendLine(GetInventoryInformation());

            builder.AppendLine("COMMENT");
            builder.AppendLine(Comment);

            builder.AppendLine();
            builder.AppendLine("VALIDATION");
            builder.AppendLine(GetValidationInformation());

            return builder.ToString();
        }

        public string GetInformation()
        {
            return GetMerchantInformation();
        }

        public string GetGFFInformation()
        {
            return _utm.ToString();
        }

        public void ExportInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetMerchantInformation(),
                Encoding.UTF8);
        }

        public void ExportInventoryInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInventoryInformation(),
                Encoding.UTF8);
        }

        public void ExportGFFInformation(
            string filePath)
        {
            File.WriteAllText(
                filePath,
                GetGFFInformation(),
                Encoding.UTF8);
        }

        public override string ToString()
        {
            return GetMerchantInformation();
        }

        #endregion
    }
}
