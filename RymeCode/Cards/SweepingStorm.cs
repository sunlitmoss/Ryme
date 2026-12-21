using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Cards;

public class SweepingStorm() : FlurryCard(2, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move)
    ];

    protected override int FlurryAmount => 3;

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play);

    protected override async Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play);

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(4);
}