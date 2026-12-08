using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Utils;

public static class FlurryKeyword
{
    [CustomEnum] [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Flurry;
}

public class FlurryTracker() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Keywords.Contains(FlurryKeyword.Flurry)) 
            await PowerCmd.Apply<FlurryPower>(choiceContext, cardPlay.Player.Creature,
                1, cardPlay.Player.Creature, cardPlay.Card, true);
    }
}