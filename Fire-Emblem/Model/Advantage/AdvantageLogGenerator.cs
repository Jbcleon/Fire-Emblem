using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Advantage;

public class AdvantageLogGenerator
{
    public string GenerateLog(double wtb, Unit firstUnit, Unit secondUnit)
    {
        string nameFirstUnit = firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
        string weaponFirstUnit = firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);

        string nameSecondUnit = secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
        string weaponSecondUnit = secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);
        string advantageMessage = wtb switch
        {
            1.0 => "Ninguna unidad tiene ventaja con respecto a la otra",
            1.2 =>
                $"{nameFirstUnit} ({weaponFirstUnit}) tiene ventaja con respecto a {nameSecondUnit} ({weaponSecondUnit})",
            0.8 =>
                $"{nameSecondUnit} ({weaponSecondUnit}) tiene ventaja con respecto a {nameFirstUnit} ({weaponFirstUnit})",
            _ => throw new ArgumentOutOfRangeException(nameof(wtb), "Valor de ventaja no soportado")
        };

        return advantageMessage;
    }
}