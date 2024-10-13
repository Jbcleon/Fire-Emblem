using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class AdvantageReporter
{
    private readonly Unit _firstUnit;
    private readonly Unit _secondUnit;

    public AdvantageReporter(Unit firstUnit, Unit secondtUnit)
    {
        _firstUnit = firstUnit;
        _secondUnit = secondtUnit;
    }

    public void ReportAdvantage()
    {
        double wtb = WeaponTriangle.GetWtbFromWeaponTriangle(_firstUnit, _secondUnit);
        string advantageMessage = GetAdvantageMessage(wtb);
        RoundInfoView.ShowAdvantageMessage(advantageMessage);
    }

    private string GetAdvantageMessage(double wtb)
    {
        Dictionary<double, string> advantageMessage = new Dictionary<double, string>()
        {
            { 1.0, "Ninguna unidad tiene ventaja con respecto a la otra" },
            {
                1.2,
                $"{_firstUnit.UnitInfo[UnitStringAtribute.Name]} ({_firstUnit.UnitInfo[UnitStringAtribute.Weapon]}) tiene ventaja con respecto a {_secondUnit.UnitInfo[UnitStringAtribute.Name]} ({_secondUnit.UnitInfo[UnitStringAtribute.Weapon]})"
            },
            {
                0.8,
                $"{_secondUnit.UnitInfo[UnitStringAtribute.Name]} ({_secondUnit.UnitInfo[UnitStringAtribute.Weapon]}) tiene ventaja con respecto a {_firstUnit.UnitInfo[UnitStringAtribute.Name]} ({_firstUnit.UnitInfo[UnitStringAtribute.Weapon]})"
            }
        };
        return advantageMessage[wtb];
    }
}