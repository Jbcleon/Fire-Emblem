using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.CombatManagement;

public static class UnitCombatStatsManager
{
    public static void InitializeCombatStats(Unit unit)
    {
        unit.CombatStats = unit.BaseStats.Clone();
    }

    public static void HandleDamage(Unit defensiveUnit, int damage)
    {
        defensiveUnit.CombatStats.SubtractAmountToValue(StatType.HP, damage);
        if (defensiveUnit.CombatStats.GetValue(StatType.HP) < 0)
        {
            defensiveUnit.CombatStats.SetValue(StatType.HP, 0);
        }
    }
}