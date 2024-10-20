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
        ApplySkillsToAllUnits();
        GenerateAlterEffectLogsForAllUnits();
        ApplyNeutralizersToAllUnits();
        GenerateNeutralizeEffectLogsForAllUnits();
    }

    public void ApplyDamageEffects()
    {

    }

    private void ApplySkillsToAllUnits()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;
            skills.ApplySkills(unit);
        }
    }

    private void GenerateAlterEffectLogsForAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectProcessingContext context = new EffectProcessingContext(unit);
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(context);
            effectLogGenerator.GenerateAlterEffectLogs();
        }
    }

    private void ApplyNeutralizersToAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectProcessingContext context = new EffectProcessingContext(unit);
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(context);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }
    }

    private void GenerateNeutralizeEffectLogsForAllUnits()
    {
        foreach (Unit unit in _units)
        {
            EffectProcessingContext context = new EffectProcessingContext(unit);
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(context);
            effectLogGenerator.GenerateNeutralizeEffectLogs();
        }
    }
}
