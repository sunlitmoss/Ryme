using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class Bank() : RymeCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(6, ValueProp.Move),
        new CardsVar(1)
    ];

    private static bool HasRetain(CardModel c) =>
        c.ShouldRetainThisTurn ||
        c.Keywords.Contains(CardKeyword.Retain) ||
        c.Keywords.Contains(MullKeyword.Mull);

protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        if (IsUpgraded)
        {
            var chosen = (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue),
                context: choiceContext,
                player: Owner,
                filter: c => !HasRetain(c),
                source: this)).FirstOrDefault();
            if (chosen != null)
                chosen.GiveSingleTurnRetain(); 
            return;
        }

        var pile = PileType.Hand.GetPile(Owner);
        var candidates = pile.Cards.Where(c => !HasRetain(c)).ToList();
        var randomCard = candidates.Count > 0 
            ? Owner.RunState.Rng.CombatCardSelection.NextItem(candidates) 
            : null;
        if (randomCard != null)
            randomCard.GiveSingleTurnRetain();
    }

    protected override void OnUpgrade() =>
        DynamicVars.Block.UpgradeValueBy(2);
}