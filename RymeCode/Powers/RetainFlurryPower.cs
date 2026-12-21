using MegaCrit.Sts2.Core.Entities.Powers;
using Ryme.RymeCode.Powers;

namespace Ryme.RymeCode.Powers;

public class RetainFlurryPower() : RymePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
}

