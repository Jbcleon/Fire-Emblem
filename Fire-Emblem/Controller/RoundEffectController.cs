using Fire_Emblem.EffectLogsGenerators;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Processors;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class RoundEffectController
{
    private readonly EffectLogsManager _effectLogsManager;
    private readonly IEffectProcessor _generalEffectProcessor;
    private readonly Unit[] _units;

    public RoundEffectController(Unit firstUnit, Unit secondUnit)
    {
        _units = new Unit[] { firstUnit, secondUnit };
        _generalEffectProcessor = new GeneralEffectProcessor(firstUnit, secondUnit);
        _effectLogsManager = new EffectLogsManager(firstUnit, secondUnit);
    }

    public void HandleEffects()
    {
        ConditionEffectPairList conditionEffectPairList = GetConditionEffectPairList();
        ApplyPrimaryEffects(conditionEffectPairList);
        GenerateAlterEffectLogs();
        ProcessNeutralizers();
        GenerateNeutralizerEffectLogs();
        ApplyGeneralEffects();
        ApplySecondaryEffects(conditionEffectPairList);
        ApplyTertiaryEffects(conditionEffectPairList);
        GenerateDamageEffectLogs();
        GenerateHealingEffectLogs();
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
    private void ApplyPrimaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Primary);
    }

    private void GenerateAlterEffectLogs()
    {
        _effectLogsManager.GenerateAlterEffectLogs();
    }

    private void GenerateNeutralizerEffectLogs()
    {
        _effectLogsManager.GenerateNeutralizerEffectLogs();
    }
    private void ApplyGeneralEffects()
    {
        ApplyEffects();
    }

    private void ApplySecondaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Secondary);
    }

    private void ApplyTertiaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Tertiary);
    }

    private void GenerateDamageEffectLogs()
    {
        _effectLogsManager.GenerateDamageEffectLogs();
    }

    private void GenerateHealingEffectLogs()
    {
        _effectLogsManager.GenerateHealingEffectLogs();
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

    private void DisplayEffects()
    {
        foreach (Unit unit in _units)
        {
            SkillsManagerView.ShowEffectLogs(unit);
        }
    }

    public void RevertEffects()
    {
        _generalEffectProcessor.Revert();
    }
}