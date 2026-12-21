using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.Cards.BaseCards;

namespace Ryme.RymeCode.Cards;


public class SturdyPaper() : WrappingCard<RetainModifier>(CardRarity.Common)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];
    protected override int ModAmount => 1;
    protected override int InitialCost => 1;

    protected override Func<CardModel, bool>? ExtraFilter => (c => !c.Keywords.Contains(CardKeyword.Retain));
}

public class RetainModifier : CardModifier
{
    public override void OnInitialApplication()
    {
        Owner?.AddKeyword(CardKeyword.Retain);
    }

}