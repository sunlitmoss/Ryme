using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Ryme.RymeCode.AuraLibrary;
using Ryme.RymeCode.Cards.BaseCards;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Cards;

public class WarmHearth() : GiftCard<WarmHearthPower>(CardRarity.Common, meltingAmount: 3, powAmount: 3) {}

public class WarmHearthPower : RymePower, IAuraPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEndLate(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !Owner.IsPlayer) return;
        var player = Owner.Player;
        if (player != null) await CreatureCmd.GainBlock(player.Creature, new BlockVar(Amount, ValueProp.Move), null);
    }
}