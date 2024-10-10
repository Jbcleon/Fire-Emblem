using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public static class AdvantageReporter
{
    public static void ReportAdvantage(Unit firstUnit, Unit secondUnit)
    {
        double wtb = WeaponTriangle.GetWtbFromWeaponTriangle(firstUnit, secondUnit);
        string advantageMessage = GetAdvantageMessage(firstUnit, secondUnit, wtb);
        RoundInfoView.ShowAdvantageMessage(advantageMessage);
    }

    private static string GetAdvantageMessage(Unit firstUnit, Unit secondUnit, double wtb)
    {
        Dictionary<double, string> advantageMessage = new Dictionary<double, string>()
        {
            { 1.0, "Ninguna unidad tiene ventaja con respecto a la otra" },
            {
                1.2,
                $"{firstUnit.UnitInfo[UnitStringAtribute.Name]} ({firstUnit.UnitInfo[UnitStringAtribute.Weapon]}) tiene ventaja con respecto a {secondUnit.UnitInfo[UnitStringAtribute.Name]} ({secondUnit.UnitInfo[UnitStringAtribute.Weapon]})"
            },
            {
                0.8,
                $"{secondUnit.UnitInfo[UnitStringAtribute.Name]} ({secondUnit.UnitInfo[UnitStringAtribute.Weapon]}) tiene ventaja con respecto a {firstUnit.UnitInfo[UnitStringAtribute.Name]} ({firstUnit.UnitInfo[UnitStringAtribute.Weapon]})"
            }
        };
        return advantageMessage[wtb];
    }
}