using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Ryme.RymeCode.Utils;

public abstract class MullModifier : CardModifier
{
    protected abstract string MullEffect { get;}

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player) return Task.CompletedTask;
        if (Owner?.Pile?.Type != PileType.Hand) return Task.CompletedTask;
        Mull();
        return Task.CompletedTask;
    }

    protected abstract void Mull();
    
    public override void ModifyDescriptionPost(Creature? target, ref string description)
    {
        description += "\n [gold]Mull:[/gold] " + MullEffect + ".";
    }
}


[HarmonyPatch(typeof(CardModel), nameof(CardModel.ShouldRetainThisTurn), MethodType.Getter)]
public static class MullRetainPatch
{
    public static void Postfix(CardModel __instance, ref bool __result)
    {
        if (__result) return;
        if (CardModifier.Modifiers(__instance).OfType<MullModifier>().Any())
            __result = true;
    }
}