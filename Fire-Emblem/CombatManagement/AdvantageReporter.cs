using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class AdvantageReporter
{
    private readonly Unit _firstUnit;
    private readonly Unit _secondUnit;
    private readonly WeaponTriangle _weaponTriangle;

    public AdvantageReporter(Unit firstUnit, Unit secondtUnit)
    {
        _firstUnit = firstUnit;
        _secondUnit = secondtUnit;
        _weaponTriangle = new WeaponTriangle(_firstUnit, _secondUnit);
    }

    public void ReportAdvantage()
    {

        double wtb = _weaponTriangle.GetWtbFromWeaponTriangle();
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
                $"{_firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({_firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)}) tiene ventaja con respecto a {_secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({_secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)})"
            },
            {
                0.8,
                $"{_secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({_secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)}) tiene ventaja con respecto a {_firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ({_firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon)})"
            }
        };
        return advantageMessage[wtb];
    }
}