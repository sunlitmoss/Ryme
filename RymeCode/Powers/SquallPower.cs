using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Powers;

public class SquallPower() : RymePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (applier != Owner) return;
        if (power is not FlurryPower) return;
        if (amount <= 0) return;
        await DamageCmd.Attack(Amount)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);
    }
}