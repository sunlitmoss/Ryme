using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Ryme.RymeCode.Utils;

public class MeltingModifier : CardModifier
{
    public override async Task BeforeSideTurnStart(PlayerChoiceContext ctx, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player) return;
        if (Owner?.Pile?.Type != PileType.Hand) return;
        Amount--;
        if (Amount <= 0) await CardCmd.Exhaust(ctx, Owner);
    }
    
    public override void ModifyDescriptionPost(Creature? target, ref string description)
    {
        description += "\n [gold]Melting[/gold] " + Amount + ".";
    }
}