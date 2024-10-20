using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Advantage;

public class AdvantageLogGenerator
{
    public string GenerateMessage(double wtb, Unit firstUnit, Unit secondUnit)
    {
        Dictionary<double, string> advantageMessage = new Dictionary<double, string>()
        {
            { 1.0, "Ninguna unidad tiene ventaja con respecto a la otra" },
            {
                1.2,
                $"{firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)}) tiene ventaja con respecto a {secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)})"
            },
            {
                0.8,
                $"{secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)}) tiene ventaja con respecto a {firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)})"
            }
        };

        return advantageMessage[wtb];
    }
}