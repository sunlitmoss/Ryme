using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Powers;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class FlurryCard(int cost, CardRarity rarity, TargetType target) : RymeCard(cost, CardType.Attack,
    rarity, target)
{
    
    protected abstract int FlurryAmount { get; }
    
    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.GetPowerAmount<FlurryPower>() >= FlurryAmount;
    
    protected virtual IEnumerable<CardKeyword> AdditionalKeywords =>
        Enumerable.Empty<CardKeyword>();
    
    public sealed override IEnumerable<CardKeyword> CanonicalKeywords => 
        new List<CardKeyword> { FlurryKeyword.Flurry }
            .Concat(AdditionalKeywords);

    protected abstract Task basePlay(PlayerChoiceContext choiceContext, CardPlay play);
    protected abstract Task flurryPlay(PlayerChoiceContext choiceContext, CardPlay play);
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await basePlay(choiceContext, play);
        if (Owner.Creature.GetPowerAmount<FlurryPower>() >=  FlurryAmount) 
            await flurryPlay(choiceContext, play);
    }

}