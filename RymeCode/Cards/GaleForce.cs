using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class GaleForce() : FlurryCard(2, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(14),
        new ExtraDamageVar(28),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(FlurryMultiplier)
    ];

    private static decimal FlurryMultiplier(CardModel card, Creature? target) =>
        card.Owner?.Creature?.GetPowerAmount<FlurryPower>() >= GaleFlurryThreshold ? 1 : 0;

    protected override int FlurryAmount => GaleFlurryThreshold;
    private const int GaleFlurryThreshold = 5;
    
    protected override async Task BasePlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)            
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);    }

    protected override Task FlurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        Task.CompletedTask;

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(4);
        DynamicVars.ExtraDamage.UpgradeValueBy(8);
    }
}
