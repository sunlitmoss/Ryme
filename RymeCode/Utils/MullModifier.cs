using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace Ryme.RymeCode.Utils;

public abstract class MullModifier : CardModifier
{
    public abstract string MullEffectDescription { get;}
    public string MullDescription => "\n [gold]Mull:[/gold] " + MullEffectDescription + ".";
    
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
}

public class MullKeyword
{
    [CustomEnum] [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Mull;
}

public class MullVar : DynamicVar
{
    public const string DefaultName = "Mull";

    public MullVar(decimal value) : base(DefaultName, value) { }

    public MullVar(string name, decimal value) : base(name, value) { }
}

public static class DynamicVarsMullExtension
{
    public static MullVar Mull(this DynamicVarSet vars) =>
        (MullVar)vars[MullVar.DefaultName];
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