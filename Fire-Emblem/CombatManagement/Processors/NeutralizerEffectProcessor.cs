using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public static class NeutralizerEffectProcessor
{
    public static void ProcessNeutralizedEffects(Unit unit)
    {
        AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
        string unitName = unit.UnitInfo[UnitStringAtribute.Name];
        foreach (StatType stat in effectInfo.Bonus.Keys)
        {
            if (effectInfo.NeutralizedBonus[stat])
            {
                effectInfo.Bonus[stat] = 0;
                effectInfo.FirstAttackBonus[stat] = 0;
                effectInfo.FollowUpBonus[stat] = 0;
                effectInfo.NeutralizedBonusEffectsMessages.Add(
                    $"Los bonus de {stat} de {unitName} fueron neutralizados");
            }

            if (effectInfo.NeutralizedPenalty[stat])
            {
                effectInfo.Penalty[stat] = 0;
                effectInfo.FirstAttackPenalty[stat] = 0;
                effectInfo.FollowUpPenalty[stat] = 0;
                effectInfo.NeutralizedPenaltyEffectsMessages.Add(
                    $"Los penalty de {stat} de {unitName} fueron neutralizados");
            }
        }
    }
}