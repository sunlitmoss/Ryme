using BaseLib.Abstracts;
using BaseLib.Extensions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

// DREADFULLY BUGGED /:
public class VintagePaper() : WrappingCard<AddMullModifier>(CardRarity.Rare)
{
    protected override int ModAmount => 1;
    protected override int InitialCost => 3;
    protected override Func<CardModel, bool>? ExtraFilter => (c => !c.Keywords.Contains(MullKeyword.Mull));

}


public class AddMullModifier : CardModifier
{
    public override void OnInitialApplication()
    {
        Owner?.AddKeyword(MullKeyword.Mull);
        var existing = CardModifier.Modifiers(Owner!).OfType<MullAllModifier>().FirstOrDefault();
        if (existing != null)
            existing.GrowthAmount += 1;
        else
            Owner?.AddModifier<MullAllModifier>();
    }
}

public class MullAllModifier : MullModifier
{
    public int GrowthAmount = 1;  
    public override string MullEffectDescription => "Increase ALL values by";
    
    public override void ModifyDescriptionPost(Creature? target, ref string description)
        => description += "\n [gold]Mull:[/gold] " + MullEffectDescription + ".";
    protected override void Mull()
    {
        foreach (var val in Owner!.DynamicVars.Values)
        {
            if (val.Name == MullVar.DefaultName) continue;
            val.BaseValue += GrowthAmount;
        }
    }
}