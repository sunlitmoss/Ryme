using System.Runtime.InteropServices;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class TestWrap() : WrappingCard(CardRarity.Common)
{
    protected override CardModifier CreateBonus()
    {
        var mod = ModelDbExtensions.CardModifier<DamageMullModifier>(true);
        mod.Amount = 3;
        return mod;
    }
    protected override int InitialCost => 1;
}