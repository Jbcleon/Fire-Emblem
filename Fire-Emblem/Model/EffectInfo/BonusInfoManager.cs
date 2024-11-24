using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Model.Effects;

namespace Fire_Emblem.EffectInfo;

public class BonusInfoManager
{
    private readonly AppliedEffectInfo _appliedEffectInfo;

    public BonusInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }

    public void AddBonus(StatModification statModification)
    {
        AddStatModification(_appliedEffectInfo.Bonus, statModification);
    }

    public void AddAttackBonusEffect(StatModification statModification, AttackType attackType)
    {
        AlterEffectInfo effectDictionary = (attackType == AttackType.FirstAttack
            ? _appliedEffectInfo.FirstAttackBonus
            : _appliedEffectInfo.FollowUpBonus);
        AddStatModification(effectDictionary, statModification);
    }

    private void AddStatModification(AlterEffectInfo effectDictionary, StatModification statModification)
    {
        effectDictionary.AddValue(statModification.GetStat(), statModification.GetValue());
    }
}