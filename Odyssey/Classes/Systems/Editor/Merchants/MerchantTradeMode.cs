// Odyssey SDK: MerchantTradeMode.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;

namespace Odyssey.Classes.Systems.Editor.Merchants
{
    /// <summary>Defines the available merchant trade mode values.</summary>
    [Flags]
    public enum MerchantTradeMode : byte
    {
        /// <summary>Selects none (0).</summary>
        None = 0,
        /// <summary>Selects buy (1).</summary>
        Buy = 1,
        /// <summary>Selects sell (2).</summary>
        Sell = 2,
        /// <summary>Selects buy and sell (Buy | Sell).</summary>
        BuyAndSell = Buy | Sell
    }
}