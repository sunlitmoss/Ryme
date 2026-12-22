using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;

public class ColdSnap() : RymeCard(1, CardType.Attack,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6, ValueProp.Move),
        new PowerVar<FrostbitePower>(6)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play);
        foreach (var e in CombatState!.HittableEnemies)
            await PowerCmd.Apply<FrostbitePower>(choiceContext, e, DynamicVars["FrostbitePower"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() =>
        DynamicVars["FrostbitePower"].UpgradeValueBy(2);
}