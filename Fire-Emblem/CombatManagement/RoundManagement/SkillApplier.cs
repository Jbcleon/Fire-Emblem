using Fire_Emblem.CombatManagement.Processors;

namespace Fire_Emblem.CombatManagement.RoundManagement;
public class SkillApplier
{
    private readonly List<Unit> _units;

    public SkillApplier(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
    }

    public void ApplyPrimaryEffects()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;
            skills.ApplyPrimaryEffectsOfSkills(unit);
        }
        GenerateAlterEffectLogsForAllUnits();
        ApplyNeutralizersToAllUnits();
        GenerateNeutralizeEffectLogsForAllUnits();
    }

    public void ApplyDamageEffects()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;
            skills.ApplyDamageEffectsOfSkills(unit);
        }
    }


    private void GenerateAlterEffectLogsForAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateAlterEffectLogs();
        }
    }

    private void ApplyNeutralizersToAllUnits()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }
    }

    private void GenerateNeutralizeEffectLogsForAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateNeutralizeEffectLogs();
        }
    }

    private void GenerateDamageEffectLogsForAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateNeutralizeEffectLogs();
        }
    }
}
