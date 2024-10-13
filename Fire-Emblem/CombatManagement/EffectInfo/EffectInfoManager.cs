using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectInfo;

public class EffectInfoManager
{

    private AppliedEffectInfo _appliedEffectInfo;

    public EffectInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }


    public void AddBonus(StatType stat, int value)
    {
        AddBonusOrPenalty(_appliedEffectInfo.Bonus, stat, value);
    }

    public void AddPenalty(StatType stat, int value)
    {
        AddBonusOrPenalty(_appliedEffectInfo.Penalty, stat, value);
    }

    public void SetNeutralizeBonus(StatType stat)
    {
        _appliedEffectInfo.NeutralizedBonus.SetNeutralizedStat(stat);
    }

    public void SetNeutralizePenalty(StatType stat)
    {
        _appliedEffectInfo.NeutralizedPenalty.SetNeutralizedStat(stat);
    }

    public void AddAttackEffect(StatType stat, int value,
        AttackType attackType, EffectType effectType)
    {
        AlterEffectInfo effectDictionary = effectType == EffectType.Bonus
            ? (attackType == AttackType.FirstAttack
                ? _appliedEffectInfo.FirstAttackBonus
                : _appliedEffectInfo.FollowUpBonus)
            : (attackType == AttackType.FirstAttack
                ? _appliedEffectInfo.FirstAttackPenalty
                : _appliedEffectInfo.FollowUpPenalty);

        AddBonusOrPenalty(effectDictionary, stat, value);
    }

    private void AddBonusOrPenalty(AlterEffectInfo effectDictionary, StatType stat, int value)
    {
        effectDictionary.AddValue(stat, value);
    }
}