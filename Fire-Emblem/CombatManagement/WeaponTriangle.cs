using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public static class WeaponTriangle
{
    private static readonly Dictionary<(string, string), double> WeaponTriangleDict =
        new Dictionary<(string, string), double>
        {
            { ("Sword", "Axe"), 1.2 },
            { ("Sword", "Lance"), 0.8 },
            { ("Lance", "Sword"), 1.2 },
            { ("Lance", "Axe"), 0.8 },
            { ("Axe", "Lance"), 1.2 },
            { ("Axe", "Sword"), 0.8 }
        };

    public static double GetWtbFromWeaponTriangle(Unit firstUnit, Unit secondUnit)
    {
        ValueTuple<string, string> keyForGetWtb = (firstUnit.UnitInfo[UnitStringAtribute.Weapon],
            secondUnit.UnitInfo[UnitStringAtribute.Weapon]);
        double wtb = WeaponTriangleDict.GetValueOrDefault(keyForGetWtb, 1.0);
        return wtb;
    }
}