using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class Pelt() : MullCard<MullRepeatModifier>(2, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new RepeatVar(1),
        new MullVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await Atk(choiceContext, play, DynamicVars.Repeat.IntValue);
        DynamicVars.Repeat.ResetToBase();
    }

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(1);
}

public class MullRepeatModifier : MullModifier
{
    public override string MullEffectDescription => "Increase hits by";

    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner.DynamicVars.Repeat.UpgradeValueBy(mullAmt);
    }
}