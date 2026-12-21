using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;


public class IceDagger() : FlurryCard(1, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7, ValueProp.Move),
        new PowerVar<FrostbitePower>(2),
        new RepeatVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FrostbitePower>()];

    protected override int FlurryAmount => 3;

    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
       await Atk(choiceContext, play);
       await PowerCmd.Apply<FrostbitePower>(choiceContext, play.Target!, DynamicVars.Power<FrostbitePower>().IntValue,
           Owner.Creature, this);
    }

    protected override async Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var power = play.Target!.GetPower<FrostbitePower>();
        if (power is null) return;
        for (var i = 0; i < DynamicVars.Repeat.IntValue; i++) 
            await power.Trigger(power.Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Repeat.UpgradeValueBy(1);
}