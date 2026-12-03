using BaseLib.Abstracts;
using Ryme.RymeCode.Extensions;
using Godot;

namespace Ryme.RymeCode.Character;

public class RymePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Ryme.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}