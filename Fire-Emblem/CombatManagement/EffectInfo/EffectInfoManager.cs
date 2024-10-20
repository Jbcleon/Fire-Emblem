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
        AddStatModification(_appliedEffectInfo.Bonus, statModification);
    }

    public void AddPercentDamage()
    {

    }

    public void AddPenalty(StatModification statModification)
    {
        AddStatModification(_appliedEffectInfo.Penalty, statModification);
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
        AddStatModification(effectDictionary, statModification);
    }

    public void AddAttackPenaltyEffect(StatModification statModification, AttackType attackType)
    {
        AlterEffectInfo effectDictionary =  (attackType == AttackType.FirstAttack
            ? _appliedEffectInfo.FirstAttackPenalty
            : _appliedEffectInfo.FollowUpPenalty);
        AddStatModification(effectDictionary, statModification);
    }

    private void AddStatModification(AlterEffectInfo effectDictionary, StatModification statModification)
    {
        effectDictionary.AddValue(statModification.GetStat(), statModification.GetValue());
    }
}
