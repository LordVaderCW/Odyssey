using System;

namespace Odyssey.Classes.Systems.Editor.Merchants
{
    [Flags]
    public enum MerchantTradeMode : byte
    {
        None = 0,
        Buy = 1,
        Sell = 2,
        BuyAndSell = Buy | Sell
    }
}