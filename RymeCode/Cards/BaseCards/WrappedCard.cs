using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Ryme.RymeCode.Character;
using Ryme.RymeCode.Extensions;

namespace Ryme.RymeCode.Cards.BaseCards;

[Pool(typeof(TokenCardPool))]
public class WrappedCard() : RymeCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    private CardModel? _storedCard { get; set; }
    private CardModifier? _bonusEffect { get; set; }
    private CardModel? _wrappingCard { get; set; }

    public void GetDataFromPaper(CardModel? storedCard, CardModifier? bonusEffect, int initialCost, CardModel? wrappingCard)
    {
        EnergyCost.SetThisCombat(initialCost);
        _storedCard = storedCard;
        _bonusEffect = bonusEffect;
        _wrappingCard =  wrappingCard;
    }

    public override string Title => _storedCard != null ? "Wrapped " + _storedCard.Title : "Wrapped Card";
    public override string PortraitPath => _storedCard != null ? _storedCard.PortraitPath : $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string CustomPortraitPath => _storedCard != null ? _storedCard.PortraitPath : $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("WrappingCard", _wrappingCard?.Title ?? "a Wrapping Card");
    }
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        if (_storedCard != null)
            _storedCard = (CardModel)_storedCard.ClonePreservingMutability();
        if (_bonusEffect != null)
            _bonusEffect = (CardModifier)_bonusEffect.ClonePreservingMutability();
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard(_storedCard!),
        HoverTipFactory.FromCard(_wrappingCard!)
    ];

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player) return Task.CompletedTask;
        if (EnergyCost.GetResolved() > 0)
            EnergyCost.AddThisCombat(-1);
        return Task.CompletedTask;
    }

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (_storedCard == null) return Task.CompletedTask;
        if (_bonusEffect != null)
            CardModifier.AddModifier(_storedCard, _bonusEffect);
        TransformIntoAfterPlay = _storedCard;
        return Task.CompletedTask;
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        var resultLocationForCardPlay = base.GetResultLocationForCardPlay();
        if (resultLocationForCardPlay.pileType == PileType.Discard)
        {
            resultLocationForCardPlay.pileType = PileType.Hand;
        }
        return resultLocationForCardPlay;
    }
    
    protected override void OnUpgrade() =>
        EnergyCost.UpgradeBy(-1);
}