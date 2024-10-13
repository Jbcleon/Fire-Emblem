using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class NeutralizerEffectProcessor
{

    private readonly Unit _unit;

    public NeutralizerEffectProcessor(Unit unit)
    {
        _unit = unit;
    }

    public void ProcessNeutralizedEffects()
    {
        AppliedEffectInfo effectInfo = _unit.AppliedEffectInfo;
        string unitName = _unit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
        foreach (StatType stat in effectInfo.Bonus.GetKeys())
        {
            if (effectInfo.NeutralizedBonus.GetValue(stat))
            {
                effectInfo.Bonus.SetValueToZero(stat);
                effectInfo.FirstAttackBonus.SetValueToZero(stat);
                effectInfo.FollowUpBonus.SetValueToZero(stat);
                effectInfo.NeutralizedBonusEffectsMessages.AddMessage(
                    $"Los bonus de {stat} de {unitName} fueron neutralizados");
            }

            if (effectInfo.NeutralizedPenalty.GetValue(stat))
            {
                effectInfo.Penalty.SetValueToZero(stat);
                effectInfo.FirstAttackPenalty.SetValueToZero(stat);
                effectInfo.FollowUpPenalty.SetValueToZero(stat);
                effectInfo.NeutralizedPenaltyEffectsMessages.AddMessage(
                    $"Los penalty de {stat} de {unitName} fueron neutralizados");
            }
        }
    }
}