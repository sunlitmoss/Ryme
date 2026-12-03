using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.AuraLibrary;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards.BaseCards;

public abstract class GiftCard<TPower>(CardRarity cardRarity, int meltingAmount, int powAmount) : 
        RymeCard(-1, CardType.Skill, cardRarity, TargetType.None), 
        IAuraCard 
        where TPower : PowerModel
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Unplayable,
        CardKeyword.Retain
    ];
    
    protected override void AddExtraArgsToDescription(LocString description)
    {
        var melting = CardModifier.Modifiers(this).OfType<MeltingModifier>().FirstOrDefault();
        int display = melting?.Amount ?? meltingAmount;
        description.Add("Melting", display);
    }

    public override void AfterCreated()
    {
        CardModifier.AddModifier<MeltingModifier>(this, meltingAmount);
        base.AfterCreated();
    }

    public Type AuraPowerType => typeof(TPower);
    public int Amount { get; } = powAmount;

    public async Task ApplyAuraPower(Player p, int amt)
    {
        await PowerCmd.Apply<TPower>(new ThrowingPlayerChoiceContext(), p.Creature, amt, p.Creature, this);
    }
}