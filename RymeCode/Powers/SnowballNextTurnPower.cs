using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Ryme.RymeCode.Cards;

namespace Ryme.RymeCode.Powers;

public class SnowballNextTurnPower : RymePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player) return;

        for (var i = 0; i < Amount; i++)
        {
            var snowball = combatState.CreateCard<Snowball>(Owner.Player);
            await CardPileCmd.AddGeneratedCardToCombat(snowball, PileType.Hand, Owner.Player);
        }

        await PowerCmd.Remove(this);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Snowball>()];
}