using Fire_Emblem.EffectLogsGenerators;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Enums;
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

    public void HandleEffectsBeforeCombat()
    {
        ConditionEffectPairList conditionEffectPairList = GetConditionEffectPairList();
        ApplyPrimaryEffects(conditionEffectPairList);
        GenerateAlterEffectLogs();
        ProcessNeutralizers();
        GenerateNeutralizerEffectLogs();
        _generalEffectProcessor.Apply();
        ApplySecondaryEffects(conditionEffectPairList);
        ApplyTertiaryEffects(conditionEffectPairList);
        ApplyQuaternaryEffects(conditionEffectPairList);
        GenerateDamageEffectLogs();
        GenerateHealingEffectLogs();
        GenerateCounterAttackEffectLogs();
        GenerateGuaranteedFollowUpEffectLogs();
        GenerateNegationFollowUpEffectLogs();
        GenerateNeutralizeNegationFollowUpEffectLogs();
        GenerateNeutralizeGuaranteedFollowUpEffectLogs();

    }

    public void HandleEffectsAfterCombat()
    {
        ConditionEffectPairList conditionEffectPairList = GetConditionEffectPairList();
        ApplyQuinaryEffects(conditionEffectPairList);
    }

    public void DisplayEffectsBeforeCombat()
    {
        foreach (Unit unit in _units)
        {
            SkillsManagerView.ShowEffectLogsBeforeCombat(unit);
        }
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

    private void ApplySecondaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Secondary);
    }

    private void ApplyTertiaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Tertiary);
    }

    private void ApplyQuaternaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Quaternary);
    }

    private void ApplyQuinaryEffects(ConditionEffectPairList conditionEffectPairList)
    {
        conditionEffectPairList.ApplyEffectsByPriority(Priority.Quinary);
    }

    private void GenerateDamageEffectLogs()
    {
        _effectLogsManager.GenerateDamageEffectLogs();
    }

    private void GenerateHealingEffectLogs()
    {
        _effectLogsManager.GenerateHealingEffectLogs();
    }

    private void GenerateCounterAttackEffectLogs()
    {
        _effectLogsManager.GenerateCounterAttackEffectLogs();
    }

    private void GenerateGuaranteedFollowUpEffectLogs()
    {
        _effectLogsManager.GenerateGuaranteedFollowUpEffectLogs();
    }

    private void GenerateNegationFollowUpEffectLogs()
    {
        _effectLogsManager.GenerateNegationFollowUpEffectLogs();
    }

    private void GenerateNeutralizeGuaranteedFollowUpEffectLogs()
    {
        _effectLogsManager.GenerateNeutralizeGuaranteedFollowUpEffectLogs();
    }

    private void GenerateNeutralizeNegationFollowUpEffectLogs()
    {
        _effectLogsManager.GenerateNeutralizeNegationFollowUpEffectLogs();
    }


    private void ProcessNeutralizers()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }
    }




    public void RevertEffects()
    {
        _generalEffectProcessor.Revert();
    }
}