using Fire_Emblem.CombatManagement.EffectLogsGenerators;

namespace Fire_Emblem.CombatManagement.SkillAppliers;

public class DamageEffectApplier : SkillApplier
{
    public DamageEffectApplier(Unit firstUnit, Unit secondUnit) : base(firstUnit, secondUnit)
    {
    }

    public override void Apply()
    {
        ApplyEffectsForAllUnits(unit => unit.SkillsNames.ApplyDamageEffectsOfSkills(unit));
        ApplyEffectsInReverse(unit => unit.SkillsNames.ApplyFinallyDamageEffectsOfSkills(unit));
        GenerateLogs();
    }

    private void ApplyEffectsForAllUnits(Action<Unit> effectApplication)
    {
        foreach (Unit unit in _units)
        {
            effectApplication(unit);
        }
    }

    private void ApplyEffectsInReverse(Action<Unit> effectApplication)
    {
        for (int i = _units.Count - 1; i >= 0; i--)
        {
            effectApplication(_units[i]);
        }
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
