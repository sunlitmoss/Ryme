using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class MullCard<TMod>(int cost, CardType cardType, CardRarity rarity, TargetType targetType) :
    RymeCard(cost, cardType,  rarity, targetType) where TMod : MullModifier
{
    protected virtual IEnumerable<CardKeyword> AdditionalKeywords =>
        Enumerable.Empty<CardKeyword>();
    
    public sealed override IEnumerable<CardKeyword> CanonicalKeywords => 
        new List<CardKeyword> { MullKeyword.Mull }
            .Concat(AdditionalKeywords);

    protected virtual IEnumerable<IHoverTip> AdditionalHovertips =>
        Enumerable.Empty<IHoverTip>();
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => 
        new List<IHoverTip> { HoverTipFactory.FromKeyword(CardKeyword.Retain) }
            .Concat(AdditionalHovertips);
    
    protected override void AddExtraArgsToDescription(LocString description)
    {
        var mod = ModelDbExtensions.CardModifier<TMod>(true);
        var amount = DynamicVars.Mull().IntValue;
        description.Add("MullEffect", $"\n [gold]Mull:[/gold] {mod.MullEffectDescription} {amount}.");
    }

    public override void AfterCreated()
    {
        CardModifier.AddModifier<TMod>(this);
        base.AfterCreated();
        
    }
}