using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class FrostySlide() : MullCard<MullDamageBlockModifier>(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3,ValueProp.Move),
        new BlockVar(3,ValueProp.Move),
        new MullVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play);
        await Block(play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars.Block.UpgradeValueBy(2);
    }
}

public class MullDamageBlockModifier : MullModifier
{
    public override string MullEffectDescription => "Increase damage and [gold]Block[/gold] by";

    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner.DynamicVars.Damage.UpgradeValueBy(mullAmt);
        Owner.DynamicVars.Block.UpgradeValueBy(mullAmt);
    }
}