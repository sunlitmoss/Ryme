using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class PackAndRoll() : RymeCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5, ValueProp.Move),
        new ("Snowball", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Snowball>(),
        HoverTipFactory.FromKeyword(FlurryKeyword.Flurry)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play);
        await Snowball.CreateInHand(Owner, CombatState!, Owner);
        await PowerCmd.Apply<SnowballNextTurnPower>(choiceContext, Owner.Creature, DynamicVars["Snowball"].IntValue,
            Owner.Creature, this, true);
    }

    protected override void OnUpgrade() => DynamicVars["Snowball"].UpgradeValueBy(1);
}