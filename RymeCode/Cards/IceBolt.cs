using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;

public class IceBolt() : FlurryCard(0, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override int FlurryAmount => 2;

    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.GetPowerAmount<FlurryPower>() >= DynamicVars["FlurryAmount"].IntValue;
       
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(2, ValueProp.Move),
        new ("FlurryAmount", FlurryAmount)
    ];

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await Atk(choiceContext, play);
    }

    protected override Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        DynamicVars["FlurryAmount"].UpgradeValueBy(DynamicVars["FlurryAmount"].IntValue);
        DynamicVars.Damage.UpgradeValueBy(DynamicVars.Damage.IntValue);
        return Task.CompletedTask;
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        var resultLocationForCardPlay = base.GetResultLocationForCardPlay();

        if (Owner.Creature.GetPowerAmount<FlurryPower>() >= DynamicVars["FlurryAmount"].IntValue &&
            resultLocationForCardPlay.pileType == PileType.Discard)
            resultLocationForCardPlay.pileType = PileType.Hand;

        return resultLocationForCardPlay;
    }

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(1);
}