using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class WrappingCard(CardRarity cardRarity) : RymeCard(0, CardType.Skill, cardRarity, TargetType.Self)
{
    protected abstract CardModifier CreateBonus();   
    protected abstract int InitialCost { get; }      
    protected virtual Func<CardModel, bool>? WrapFilter => null;
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CardModel? selected = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            context: choiceContext, player: Owner, filter: WrapFilter, source: this)).FirstOrDefault();
        if (selected == null) return;

        CardModel clone = selected.CreateClone();

        var wrapped = (WrappedCard)CombatState!.CreateCard<WrappedCard>(Owner);
        wrapped.GetDataFromPaper(clone, CreateBonus(), InitialCost);

        await CardCmd.Transform(selected, wrapped);
    }
    
}