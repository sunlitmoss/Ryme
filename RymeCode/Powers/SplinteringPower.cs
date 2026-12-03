using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ryme.RymeCode.Powers;

public class SplinteringPower : RymePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource)
    {
        if (!target.HasPower<FrostbitePower>()) return;
        await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies.Where(c => c != target), new DamageVar(Amount, ValueProp.Unpowered), Owner);
    }

    // public async override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented,
    //     float deathAnimLength)
    // {
    //     if (!creature.HasPower<FrostbitePower>()) return;
    //     await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies, new DamageVar(Amount, ValueProp.Unpowered), Owner);
    // }
}