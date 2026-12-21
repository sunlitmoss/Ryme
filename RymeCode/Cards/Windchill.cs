using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Cards;

public class Windchill() : FlurryCard(1, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<VulnerablePower>(2),
        new DamageVar(9, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override int FlurryAmount => 3;

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play);

    protected override async Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target!, DynamicVars.Vulnerable.IntValue, Owner.Creature, this);

    protected override void OnUpgrade() =>
        DynamicVars.Vulnerable.UpgradeValueBy(1);
}