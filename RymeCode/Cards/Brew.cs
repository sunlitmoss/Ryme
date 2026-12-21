using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class Brew() : MullCard<MullEnergyGainModifier>(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<CardKeyword> AdditionalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new MullVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);

    protected override void OnUpgrade() =>
        DynamicVars.Energy.UpgradeValueBy(1);
}

public class MullEnergyGainModifier : MullModifier
{
    public override string MullEffectDescription => "Increase energy gain by";

    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner.DynamicVars.Energy.UpgradeValueBy(mullAmt);
    }
}