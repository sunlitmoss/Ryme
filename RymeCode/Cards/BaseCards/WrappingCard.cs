using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class WrappingCard<TMod>(CardRarity cardRarity) : RymeCard(0, CardType.Skill, cardRarity, TargetType.Self)
            where TMod : CardModifier
{
    private CardModifier CreateBonus()
    {
        var mod = ModelDbExtensions.CardModifier<TMod>(true);
        mod.Amount = ModAmount;
        return mod;
    }
    
    protected abstract int ModAmount { get; }
    protected abstract int InitialCost { get; }      
    protected virtual Func<CardModel, bool>? ExtraFilter => null;
    
    private Func<CardModel, bool> WrapFilter => card =>
        card is not WrappedCard
        && (ExtraFilter?.Invoke(card) ?? true);
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CardModel? selected = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            context: choiceContext, player: Owner, filter: WrapFilter, source: this)).FirstOrDefault();
        if (selected == null) return;

        CardModel clone = selected.CreateClone();

        var wrapped = (WrappedCard)CombatState!.CreateCard<WrappedCard>(Owner);
        wrapped.GetDataFromPaper(clone, CreateBonus(), InitialCost, this);

        await CardCmd.Transform(selected, wrapped);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}