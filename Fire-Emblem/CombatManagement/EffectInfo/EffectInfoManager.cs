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
        AddModification(_appliedEffectInfo.Bonus, statModification);
    }

    public void AddPenalty(StatModification statModification)
    {
        AddModification(_appliedEffectInfo.Penalty, statModification);
    }

    public void SetNeutralizeBonus(StatType stat)
    {
        _appliedEffectInfo.NeutralizedBonus.SetNeutralizedStat(stat);
    }

    public void SetNeutralizePenalty(StatType stat)
    {
        _appliedEffectInfo.NeutralizedPenalty.SetNeutralizedStat(stat);
    }

    public void AddAttackBonusEffect(StatModification statModification, AttackType attackType)
    {
        AlterEffectInfo effectDictionary = (attackType == AttackType.FirstAttack
            ? _appliedEffectInfo.FirstAttackBonus
            : _appliedEffectInfo.FollowUpBonus);
        AddModification(effectDictionary, statModification);
    }

    public void AddAttackPenaltyEffect(StatModification statModification, AttackType attackType)
    {
        AlterEffectInfo effectDictionary =  (attackType == AttackType.FirstAttack
            ? _appliedEffectInfo.FirstAttackPenalty
            : _appliedEffectInfo.FollowUpPenalty);
        AddModification(effectDictionary, statModification);
    }

    private void AddModification(AlterEffectInfo effectDictionary, StatModification statModification)
    {
        effectDictionary.AddValue(statModification.GetStat(), statModification.GetValue());
    }
}
