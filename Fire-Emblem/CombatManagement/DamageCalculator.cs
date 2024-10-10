using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public static class DamageCalculator
{
    public static int GetDamageOfUnit(Unit attackingUnit, Unit defensiveUnit)
    {
        int defensiveStat = GetDefensiveStat(attackingUnit, defensiveUnit);

        int damage = (int)Math.Floor(attackingUnit.CombatStats[StatType.Atk] *
                                     WeaponTriangle.GetWtbFromWeaponTriangle(attackingUnit, defensiveUnit)) -
                     defensiveStat;
        return Math.Max(damage, 0);
    }

    private static int GetDefensiveStat(Unit attackingUnit, Unit defensiveUnit)
    {
        return attackingUnit.UnitInfo[UnitStringAtribute.Weapon] == "Magic"
            ? defensiveUnit.CombatStats[StatType.Res]
            : defensiveUnit.CombatStats[StatType.Def];
    }
}