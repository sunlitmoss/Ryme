using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Cards;

public class Heap() : RymeCard(2, CardType.Attack,
    CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int toDraw = CardPile.MaxCardsInHand - CardPile.GetCards(Owner, PileType.Hand).Count();
        if (toDraw > 0)
            await Draw(choiceContext, toDraw);
    }

    protected override void OnUpgrade() =>
        EnergyCost.UpgradeBy(-1);
}