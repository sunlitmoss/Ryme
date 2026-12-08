using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;

public class Gust() : FlurryCard(1, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9, ValueProp.Move)
    ];
    protected override int FlurryAmount => 3;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await using AttackContext context = await AttackCommand.CreateContextAsync(CombatState!, choiceContext, cardPlay);
        List<DamageResult> list = (await CreatureCmd.Damage(choiceContext, cardPlay.Target, DynamicVars.Damage.BaseValue, ValueProp.Move, this, cardPlay)).ToList();
        context.AddHit(list);
        DamageResult? damageResult = list.FirstOrDefault();
        if (damageResult != null && Owner.Creature.GetPowerAmount<FlurryPower>() >= FlurryAmount)
        {
            List<Creature> list2 = CombatState!.GetTeammatesOf(damageResult.Receiver)
                .Where(e => e.IsHittable && e != cardPlay.Target).ToList();
            if (list2.Count != 0)
            {
                context.AddHit(await CreatureCmd.Damage(choiceContext, list2, damageResult.TotalDamage + damageResult.OverkillDamage, ValueProp.Move, base.Owner.Creature, this, cardPlay, ModifyDamageHookType.Cap));
            }
        }
        
    }

    protected override Task basePlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {   
        return Task.CompletedTask;
    }

    protected override Task flurryPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}