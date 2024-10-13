namespace Fire_Emblem.CombatManagement;

public class CombatInitializer
{
    public void ApplyBaseStatSkills(CombatUnits units)
    {
        foreach (Unit unit in units.GetUnits())
        {
            BaseStatSkillApplier.ApplyBaseStatModifyingSkills(unit);
        }
    }

    public void InitializeCombatStats(CombatUnits units)
    {
        foreach (Unit unit in units.GetUnits())
        {
            UnitCombatStatsManager.InitializeCombatStats(unit);
        }
    }
}