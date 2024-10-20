using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class SkillApplier
{
    private readonly List<Unit> _units;

    public SkillApplier(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> {firstUnit, secondUnit };
    }

    public void ApplyPrimaryEffects()
    {
        foreach (Unit unit in _units)
        {
            Skills skills = unit.SkillsNames;

            skills.ApplySkills(unit);
        }
        GenerateAlterEffectLogs();
        ApplyNeutralizeEffect();
        GenerateNeutralizeEffectLog();
    }

    private void  GenerateAlterEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateAlterEffectLogs();
        }
    }

    private void ApplyNeutralizeEffect()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }
    }

    private void  GenerateNeutralizeEffectLog()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateNeutralizeEffectLogs();
        }
    }

}