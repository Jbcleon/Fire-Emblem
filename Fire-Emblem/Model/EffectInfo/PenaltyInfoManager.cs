using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Model.Effects;

namespace Fire_Emblem.EffectInfo;

public class PenaltyInfoManager
{
    private readonly AppliedEffectInfo _appliedEffectInfo;

    public PenaltyInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }

    public void AddPenalty(StatModification statModification)
    {
        AddStatModification(_appliedEffectInfo.Penalty, statModification);
    }

    public void AddAttackPenaltyEffect(StatModification statModification, AttackType attackType)
    {
        AlterEffectInfo effectDictionary = (attackType == AttackType.FirstAttack
            ? _appliedEffectInfo.FirstAttackPenalty
            : _appliedEffectInfo.FollowUpPenalty);
        AddStatModification(effectDictionary, statModification);
    }

    private void AddStatModification(AlterEffectInfo effectDictionary, StatModification statModification)
    {
        effectDictionary.AddValue(statModification.GetStat(), statModification.GetValue());
    }
}