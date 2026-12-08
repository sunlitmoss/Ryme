using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ryme.RymeCode.Powers;

public class FrostbitePower : RymePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this) return;
        if (amount <= 0) return;
        await Trigger(Owner);
    }
    
    // public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    // {
    //     if (!participants.Contains(Owner)) return;
    //     if (Amount > 0)
    //         await PowerCmd.ModifyAmount(choiceContext, this, -1, null, null);
    // }

    private static async Task Trigger(Creature creature)
    {
        var amt = creature.GetPowerAmount<FrostbitePower>();
        if (amt <= 0) return;
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), creature, amt, ValueProp.Unblockable, null, null);
    }

    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
        => [new(Amount, Character.Ryme.Color, HealthBarForecastDirection.FromRight)];
}