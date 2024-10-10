namespace Fire_Emblem.CombatManagement;

public class CombatInitializer
{
    public void ApplyBaseStatSkills(List<Unit> units)
    {
        foreach (Unit unit in units)
        {
            BaseStatSkillApplier.ApplyBaseStatModifyingSkills(unit);
        }
    }

    public void InitializeCombatStats(List<Unit> units)
    {
        foreach (Unit unit in units)
        {
            UnitCombatStatsManager.InitializeCombatStats(unit);
        }
    }
}