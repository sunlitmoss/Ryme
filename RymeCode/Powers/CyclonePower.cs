using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Powers;

public class CyclonePower() : RymePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;
        if (Owner.Player == null) return;
        var pile = PileType.Discard.GetPile(Owner.Player);
        var source = pile.Cards;
        var cards = source.ToList().UnstableShuffle(Owner.Player.RunState.Rng.CombatCardSelection).Take(Amount) ?? throw new ArgumentNullException("source.ToList().UnstableShuffle(Owner.Player.RunState.Rng.CombatCardSelection).Take(Amount)");
        foreach (var c in cards)
        {
            await CardPileCmd.Add(c, PileType.Hand);
            if (c.IsUpgradable) CardCmd.Upgrade(c);
        }
    }

    
}