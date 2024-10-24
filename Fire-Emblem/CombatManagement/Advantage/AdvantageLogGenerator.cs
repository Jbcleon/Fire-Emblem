using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Advantage;

public class AdvantageLogGenerator
{
    public string GenerateMessage(double wtb, Unit firstUnit, Unit secondUnit)
    {
        string nameFirstUnit = firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
        string weaponFirstUnit = firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);

        string nameSecondUnit = secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
        string weaponSecondUnit = secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);
        Dictionary<double, string> advantageMessage = new Dictionary<double, string>()
        {

            { 1.0, "Ninguna unidad tiene ventaja con respecto a la otra" },
            {
                1.2,
                $"{nameFirstUnit} ({weaponFirstUnit}) tiene ventaja con respecto a {nameSecondUnit} ({weaponSecondUnit})"
            },
            {
                0.8,
                $"{nameSecondUnit} ({weaponSecondUnit}) tiene ventaja con respecto a {nameFirstUnit} ({weaponFirstUnit})"
            }
        };

        return advantageMessage[wtb];
    }
}