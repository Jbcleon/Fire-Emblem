using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public static class UnitCombatStatsManager
{
    public static void InitializeCombatStats(Unit unit)
    {
        unit.CombatStats = new Dictionary<StatType, int>(unit.BaseStats);
    }

    public static void HandleDamage(Unit defensiveUnit, int damage)
    {
        defensiveUnit.CombatStats[StatType.HP] -= damage;
        if (defensiveUnit.CombatStats[StatType.HP] < 0)
        {
            defensiveUnit.CombatStats[StatType.HP] = 0;
        }
    }
}