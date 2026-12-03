using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Ryme.RymeCode.AuraLibrary;

public interface IAuraCard
{
    Type AuraPowerType {get; }
    int Amount { get;}
    Task ApplyAuraPower(Player p, int amt);
}