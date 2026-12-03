using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Ryme.RymeCode.AuraLibrary;

public class AuraReconciler() : CustomSingletonModel(HookType.Combat)
{
    private bool _reconciling;
    
    public override async Task AfterCardEnteredCombat(CardModel card) =>
        await Reconcile(card.Owner);

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy) =>
        await Reconcile(card.Owner);

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (var p in participants)
            if (p.IsPlayer)
                await Reconcile(p.Player!);
    }

    private async Task Reconcile(Player p)
    {
        if (_reconciling) return;
        if (p?.Creature == null) return;
        
        _reconciling = true;

        try
        {
            var handExpected = new Dictionary<Type, (int amt, IAuraCard card)>();
            foreach (var c in p.PlayerCombatState!.Hand.Cards)
            {
                if (c is not IAuraCard src) continue;
                if (handExpected.ContainsKey(src.AuraPowerType))
                    handExpected[src.AuraPowerType] = (handExpected[src.AuraPowerType].amt + src.Amount, src);
                else
                    handExpected[src.AuraPowerType] = (src.Amount, src);
            }

            var auraPowers = new List<PowerModel>();
            foreach (var pwr in p.Creature.Powers)
            {
                if (pwr is not IAuraPower apr) continue;
                auraPowers.Add(pwr);
            }


            foreach (var pair in handExpected)
            {
                PowerModel? found = null;
                foreach (var pwr in auraPowers)
                {
                    if (pwr.GetType() == pair.Key)
                    {
                        found = pwr;
                        break;
                    }
                }

                if (found != null)
                {
                    var delta = handExpected[pair.Key].amt - found.Amount;
                    if (delta != 0)
                        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), found, delta, null, null, true);
                }
                else
                {
                    await pair.Value.card.ApplyAuraPower(p, pair.Value.amt);
                }
            }

            foreach (var pwr in auraPowers)
            {
                if (!handExpected.ContainsKey(pwr.GetType()))
                    await PowerCmd.Remove(pwr);
            }
        }
        finally
        {
            _reconciling = false;
        }
    }
}