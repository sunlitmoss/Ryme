using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class PowerCard<TPower>(int cost, CardRarity rarity, int powAmt = 1, int upgradeBy = 1, TargetType target = TargetType.Self)
    : RymeCard(cost, CardType.Power, rarity, target) where TPower : RymePower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new IntVar("PowAmt", powAmt)
    ];
    protected sealed override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerUp();
        await PowerCmd.Apply<TPower>(choiceContext, Owner.Creature, DynamicVars["PowAmt"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PowAmt"].UpgradeValueBy(upgradeBy);
    }
}