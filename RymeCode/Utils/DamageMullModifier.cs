using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Ryme.RymeCode.Utils;

public class DamageMullModifier : MullModifier
{
    protected override string MullEffect => $"+{Amount} damage";

    protected override void Mull() =>
        Owner!.DynamicVars.Damage.BaseValue += Amount;
    

}