using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;


public class FrostedPaper() : WrappingCard<FrostedModifier>(CardRarity.Common)
{

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FrostbitePower>()];
    protected override int ModAmount => 1;
    protected override int InitialCost => 1;

    protected override Func<CardModel, bool>? ExtraFilter => (c => c.Type == CardType.Attack);
}

public class FrostedModifier : CardModifier
{
    public override bool ShouldReceiveCombatHooks => true;
    private int amt;

    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource)
    {
        if (cardSource != Owner) return Task.CompletedTask;
        amt += result.UnblockedDamage;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Owner) return;
        if (cardPlay.Target != null && amt > 0)
            await PowerCmd.Apply<FrostbitePower>(choiceContext, cardPlay.Target!, amt, Owner!.Owner.Creature, Owner);
        amt = 0;
    }
    
    public override void AddTips(List<IHoverTip> tips)
    {
        tips.Add(HoverTipFactory.FromPower<FrostbitePower>());
    }
    
    public override void ModifyDescriptionPost(Creature? target, ref string description)
    {
        description += "\n Applies [gold]Frostbite[/gold] equal to unblocked damage.";
    }

}