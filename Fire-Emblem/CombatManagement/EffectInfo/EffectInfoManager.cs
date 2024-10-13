using Fire_Emblem.Effects;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectInfo;

public class EffectInfoManager
{
    private readonly AppliedEffectInfo _appliedEffectInfo;

    public EffectInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }

    public void AddBonus(StatModification statModification)
    {
        AddBonusOrPenalty(_appliedEffectInfo.Bonus, statModification);
    }

    public void AddPenalty(StatModification statModification)
    {
        AddBonusOrPenalty(_appliedEffectInfo.Penalty, statModification);
    }

    public void SetNeutralizeBonus(StatType stat)
    {
        _appliedEffectInfo.NeutralizedBonus.SetNeutralizedStat(stat);
    }

    public void SetNeutralizePenalty(StatType stat)
    {
        _appliedEffectInfo.NeutralizedPenalty.SetNeutralizedStat(stat);
    }

    public void AddAttackEffect(StatModification statModification, AttackType attackType, EffectType effectType)
    {
        AlterEffectInfo effectDictionary = effectType == EffectType.Bonus
            ? (attackType == AttackType.FirstAttack
                ? _appliedEffectInfo.FirstAttackBonus
                : _appliedEffectInfo.FollowUpBonus)
            : (attackType == AttackType.FirstAttack
                ? _appliedEffectInfo.FirstAttackPenalty
                : _appliedEffectInfo.FollowUpPenalty);

        AddBonusOrPenalty(effectDictionary, statModification);
    }

    private void AddBonusOrPenalty(AlterEffectInfo effectDictionary, StatModification statModification)
    {
        effectDictionary.AddValue(statModification.GetStat(), statModification.GetValue());
    }
}
