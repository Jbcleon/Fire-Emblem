using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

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
        appliedEffectInfo.NeutralizedBonus[stat] = true;
    }

    public static void SetNeutralizePenalty(AppliedEffectInfo appliedEffectInfo, StatType stat)
    {
        appliedEffectInfo.NeutralizedPenalty[stat] = true;
    }

    public static void AddAttackEffect(AppliedEffectInfo appliedEffectInfo, StatType stat, int value,
        AttackType attackType, bool isBonus)
    {
        Dictionary<StatType, int> effectDictionary = isBonus
            ? (attackType == AttackType.FirstAttack
                ? appliedEffectInfo.FirstAttackBonus
                : appliedEffectInfo.FollowUpBonus)
            : (attackType == AttackType.FirstAttack
                ? appliedEffectInfo.FirstAttackPenalty
                : appliedEffectInfo.FollowUpPenalty);

        AddBonusOrPenalty(effectDictionary, stat, value);
    }

    private static void AddBonusOrPenalty(Dictionary<StatType, int> effectDictionary, StatType stat, int value)
    {
        effectDictionary[stat] += value;
    }
}