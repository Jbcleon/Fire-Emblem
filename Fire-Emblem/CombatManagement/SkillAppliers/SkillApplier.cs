namespace Fire_Emblem.CombatManagement.SkillAppliers;

public abstract class SkillApplier
{
    protected readonly List<Unit> _units;

    protected SkillApplier(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
    }

    public abstract void Apply();

    protected abstract void GenerateLogs();
}