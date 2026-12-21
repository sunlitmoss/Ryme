using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class Stockpile() : MullCard<MullSnowballModifier>(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHovertips => [HoverTipFactory.FromCard<Snowball>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
        new MullVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await Snowball.CreateInHand(Owner, DynamicVars.Cards.IntValue, CombatState!, Owner);
    }

    protected override void OnUpgrade() =>
        DynamicVars.Cards.UpgradeValueBy(1);
}

public class MullSnowballModifier : MullModifier
{
    public override string MullEffectDescription =>
        "Increase [gold]Snowballs[/gold] by";
    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner!.DynamicVars.Cards.UpgradeValueBy(mullAmt);
    }
}