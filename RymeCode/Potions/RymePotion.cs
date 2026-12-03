using BaseLib.Abstracts;
using BaseLib.Utils;
using Ryme.RymeCode.Character;

namespace Ryme.RymeCode.Potions;

[Pool(typeof(RymePotionPool))]
public abstract class RymePotion : CustomPotionModel;