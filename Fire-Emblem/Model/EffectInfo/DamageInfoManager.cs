using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;

namespace Fire_Emblem.EffectInfo;

public class DamageInfoManager
{
    private readonly AppliedEffectInfo _appliedEffectInfo;

    public DamageInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }


    public void AddExtraDamage(int extraDamage)
    {
        _appliedEffectInfo.ExtraDamageAllAttacks += extraDamage;
    }

    public void AddPercentDamageReduction(double percentDamageReduction)
    {
        _appliedEffectInfo.PercentDamageReductionAllAttacks = CalculateNewReduction(
            _appliedEffectInfo.PercentDamageReductionAllAttacks, percentDamageReduction);
    }

    public void AddAbsoluteDamageReduction(int absoluteDamage)
    {
        _appliedEffectInfo.AbsoluteDamageReduction += absoluteDamage;
    }

    public void AddAttackPercentDamageReduction(double percentDamageReduction, AttackType attackType)
    {
        if (attackType == AttackType.FirstAttack)
        {
            _appliedEffectInfo.PercentDamageReductionFirstAttack = CalculateNewReduction(
                _appliedEffectInfo.PercentDamageReductionFirstAttack, percentDamageReduction);
        }
        else
        {
            _appliedEffectInfo.PercentDamageReductionFollowUp = CalculateNewReduction(
                _appliedEffectInfo.PercentDamageReductionFollowUp, percentDamageReduction);
        }
    }

    private double CalculateNewReduction(double currentReduction, double newReduction)
    {
        return currentReduction + newReduction - (currentReduction * newReduction);
    }


    public void AddAttackExtraDamage(int extraDamage, AttackType attackType)
    {
        if (attackType == AttackType.FirstAttack)
        {
            _appliedEffectInfo.ExtraDamageFirstAttack += extraDamage;
        }
        else
        {
            _appliedEffectInfo.ExtraDamageFollowUp += extraDamage;
        }
    }
}