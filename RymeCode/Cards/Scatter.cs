using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Cards;

public class Scatter() : FlurryCard(1, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3, ValueProp.Move),
        new RepeatVar(2)
    ];

    protected override int FlurryAmount => 2;

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play, DynamicVars.Repeat.IntValue);

    protected override async Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play, DynamicVars.Repeat.IntValue);

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(1);
}