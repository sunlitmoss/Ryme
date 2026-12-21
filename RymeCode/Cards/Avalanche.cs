using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class Avalanche() : MullCard<MullEnergyDecreaseModifier>(4, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{

    protected int InitialCost => EnergyCost.Canonical;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6,ValueProp.Move),
        new RepeatVar(2),
        new MullVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play, DynamicVars.Repeat.IntValue);
        EnergyCost.ResetForDowngrade();
    }

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(2);
}

public class MullEnergyDecreaseModifier : MullModifier
{
    public override string MullEffectDescription =>
        "Decrease cost by";
    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner.EnergyCost.UpgradeBy(mullAmt * -1);
        
    }
}