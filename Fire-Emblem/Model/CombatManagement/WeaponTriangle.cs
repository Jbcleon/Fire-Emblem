using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.CombatManagement;

public class WeaponTriangle
{
    private readonly Unit _firstUnit;
    private readonly Unit _secondUnit;

    private readonly Dictionary<(string, string), double> _weaponTriangleDict =
        new Dictionary<(string, string), double>
        {
            { ("Sword", "Axe"), 1.2 },
            { ("Sword", "Lance"), 0.8 },
            { ("Lance", "Sword"), 1.2 },
            { ("Lance", "Axe"), 0.8 },
            { ("Axe", "Lance"), 1.2 },
            { ("Axe", "Sword"), 0.8 }
        };

    public WeaponTriangle(Unit firstUnit, Unit secondUnit)
    {
        _firstUnit = firstUnit;
        _secondUnit = secondUnit;
    }

    public double GetWtbFromWeaponTriangle()
    {
        ValueTuple<string, string> keyForGetWtb = (_firstUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon),
            _secondUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon));
        double wtb = _weaponTriangleDict.GetValueOrDefault(keyForGetWtb, 1.0);
        return wtb;
    }
}