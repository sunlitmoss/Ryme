using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;
using Ryme.RymeCode.Utils;

namespace Ryme.RymeCode.Cards;


public class BriskStrike() : FlurryCard(1, CardRarity.Common, TargetType.AnyEnemy)
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new EnergyVar(1)
    ];
    
    protected override int FlurryAmount => 2;

    protected override async Task basePlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await Atk(choiceContext, play);
    
    protected override async Task flurryPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await PlayerCmd.GainEnergy(1, Owner);
    

    protected override void OnUpgrade() =>
        DynamicVars.Damage.UpgradeValueBy(2);
}