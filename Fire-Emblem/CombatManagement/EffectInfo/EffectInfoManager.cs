using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectInfo;

public static class EffectInfoManager
{
    public static void AddBonus(AppliedEffectInfo appliedEffectInfo, StatType stat, int value)
    {
        AddBonusOrPenalty(appliedEffectInfo.Bonus, stat, value);
    }

    public static void AddPenalty(AppliedEffectInfo appliedEffectInfo, StatType stat, int value)
    {
        AddBonusOrPenalty(appliedEffectInfo.Penalty, stat, value);
    }

    public static void SetNeutralizeBonus(AppliedEffectInfo appliedEffectInfo, StatType stat)
    {
        appliedEffectInfo.NeutralizedBonus.SetNeutralizedStat(stat);
    }

    public static void SetNeutralizePenalty(AppliedEffectInfo appliedEffectInfo, StatType stat)
    {
        appliedEffectInfo.NeutralizedPenalty.SetNeutralizedStat(stat);
    }

    public static void AddAttackEffect(AppliedEffectInfo appliedEffectInfo, StatType stat, int value,
        AttackType attackType, EffectType effectType)
    {
        AlterEffectInfo effectDictionary = effectType == EffectType.Bonus
            ? (attackType == AttackType.FirstAttack
                ? appliedEffectInfo.FirstAttackBonus
                : appliedEffectInfo.FollowUpBonus)
            : (attackType == AttackType.FirstAttack
                ? appliedEffectInfo.FirstAttackPenalty
                : appliedEffectInfo.FollowUpPenalty);

        AddBonusOrPenalty(effectDictionary, stat, value);
    }

    private static void AddBonusOrPenalty(AlterEffectInfo effectDictionary, StatType stat, int value)
    {
        effectDictionary.AddValue(stat, value);
    }
}