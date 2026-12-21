using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;

public class Permafrost() : FlurryCard(2, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new RepeatVar(2),
        new PowerVar<RetainFlurryPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RetainFlurryPower>()
    ];

    protected override int FlurryAmount => 3;

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play, DynamicVars.Repeat.IntValue);

    protected override async Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await PowerCmd.Apply<RetainFlurryPower>(choiceContext, Owner.Creature, DynamicVars["RetainFlurryPower"].IntValue, Owner.Creature, this);

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(2);
}