using Fire_Emblem.CombatManagement.EffectLogsGenerators;

namespace Fire_Emblem.CombatManagement.SkillAppliers;

public class DamageEffectApplier : SkillAppliers.SkillApplier
{
    public DamageEffectApplier(Unit firstUnit, Unit secondUnit) : base(firstUnit, secondUnit)
    {
    }

    public override void Apply()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;
            skills.ApplyDamageEffectsOfSkills(unit);
        }
        GenerateLogs();
    }

    protected override void GenerateLogs()
    {
        foreach (Unit unit in _units)
        {
            EffectLogsGenerator effectLogsGenerator = new DamageEffectLogsGenerator(unit);
            effectLogsGenerator.GenerateLogs();
        }
    }
}