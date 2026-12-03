using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.Cards;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Utils;

public class ChandleryPile() : CustomPile(Chandlery)
{
    [CustomEnum] public static PileType Chandlery;
    
    public override string? IconPath => "res://Ryme/images/card_portraits/freeze.png";

    public override LocString? Name => new LocString("cards", "RYME-FREEZE.title");

    public override bool CardShouldBeVisible(CardModel card) => false;

    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        Log.Info("[Ryme] GetTargetPosition called");
        return new Vector2(960, 540);
    }
}

public class ChandlerySingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        Log.Info("[Ryme] Chandlery hook fired");
        var card = player.Creature.CombatState!.CreateCard<Freeze>(player);
        await CardPileCmd.AddGeneratedCardToCombat(card, ChandleryPile.Chandlery, player);
        Log.Info("[Ryme] Chandlery add completed");
    }
}