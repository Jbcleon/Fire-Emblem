namespace Fire_Emblem.CombatManagement.SkillApplier;

public class PrimaryEffectApplier : SkillApplier
{
    public PrimaryEffectApplier(Unit firstUnit, Unit secondUnit) : base(firstUnit, secondUnit)
    {
    }

    public override void Apply()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;
            skills.ApplyPrimaryEffectsOfSkills(unit);
        }
    }

    protected override void GenerateLogs()
    {
        throw new NotImplementedException();
    }
}