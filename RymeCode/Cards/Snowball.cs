using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;


public class Snowball() : RymeCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this) return Task.CompletedTask;
        CardModifier.AddModifier<DamageMullModifier>(this, 2);
        return Task.CompletedTask;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.BaseValue += 2;
    }
}