using Fire_Emblem.CombatManagement.EffectLogsGenerators;
using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundEffectManager
{
    private readonly EffectLogsManager _effectLogsManager;
    private readonly IEffectProcessor _generalEffectProcessor;
    private readonly List<Unit> _units;

    public RoundEffectManager(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
        _generalEffectProcessor = new GeneralEffectProcessor(firstUnit, secondUnit);
        _effectLogsManager = new EffectLogsManager(firstUnit, secondUnit);
    }

    public void HandleEffects()
    {
        ConditionEffectPairList conditionEffectPairList = GetConditionEffectPairList();
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Primary);
        _effectLogsManager.GenerateAlterEffectLogs();
        ProcessNeutralizers();
        _effectLogsManager.GenerateNeutralizerEffectLogs();
        ApplyEffects();
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Secondary);
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Tertiary);
        _effectLogsManager.GenerateDamageEffectLogs();
        DisplayEffects();
    }

    private ConditionEffectPairList GetConditionEffectPairList()
    {
        ConditionEffectPairList conditionEffectPairList = new ConditionEffectPairList();
        foreach (Unit unit in _units)
        {
            ConditionEffectPopulator conditionEffectPopulator = new ConditionEffectPopulator(unit);
            unit.SkillsNames.PopulateConditionEffectPairsForSkills(conditionEffectPopulator, conditionEffectPairList);
        }

        return conditionEffectPairList;
    }

    private void ProcessNeutralizers()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }
    }
    
    private void ApplyEffects()
    {
        _generalEffectProcessor.Apply();
    }

    public void RevertEffects()
    {
        _generalEffectProcessor.Revert();
    }

    private void DisplayEffects()
    {
        foreach (Unit unit in _units)
        {
            SkillsManagerView.ShowEffectLogs(unit);
        }
    }
}