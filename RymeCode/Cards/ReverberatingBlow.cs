using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;

public class ReverberatingBlow() : MullCard<MullReplayModifier>(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6,ValueProp.Move),
        new MullVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Atk(choiceContext, play);
        BaseReplayCount = 0;
    }

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(3);
}

public class MullReplayModifier : MullModifier
{
    public override string MullEffectDescription =>
        "Increase this cards [gold]Replay[/gold] by";
    protected override void Mull()
    {
        var mullAmt = Owner!.DynamicVars.Mull().IntValue;
        Owner!.BaseReplayCount += mullAmt;
    }
}