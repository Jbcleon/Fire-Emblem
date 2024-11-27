using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.CombatManagement;

public static class UnitCombatStatsManager
{
    public static void InitializeCombatStats(Unit unit)
    {
        unit.CombatStats = unit.BaseStats.Clone();
    }

    public static void HandleHpChange(Unit unit, int change)
    {
        unit.CombatStats.AddAmountToValue(StatType.HP, change);
        EnsureHpIsNonNegative(unit);
    }

    private static void EnsureHpIsNonNegative(Unit unit)
    {
        if (unit.CombatStats.GetValue(StatType.HP) < 0)
        {
            unit.CombatStats.SetValue(StatType.HP, 0);
        }
    }

}