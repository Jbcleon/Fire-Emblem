using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Model.Effects;

namespace Fire_Emblem.EffectInfo;

public class EffectInfoManager
{
    private readonly BonusInfoManager _bonusManager;
    private readonly DamageInfoManager _damageManager;
    private readonly NeutralizerInfoManager _neutralizerManager;
    private readonly PenaltyInfoManager _penaltyManager;

    public EffectInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _bonusManager = new BonusInfoManager(appliedEffectInfo);
        _penaltyManager = new PenaltyInfoManager(appliedEffectInfo);
        _damageManager = new DamageInfoManager(appliedEffectInfo);
        _neutralizerManager = new NeutralizerInfoManager(appliedEffectInfo);
    }

    public void AddBonus(StatModification statModification)
    {
        _bonusManager.AddBonus(statModification);
    }

    public void AddPenalty(StatModification statModification)
    {
        _penaltyManager.AddPenalty(statModification);
    }


    public void SetNeutralizeBonus(StatType stat)
    {
        _neutralizerManager.SetNeutralizeBonus(stat);
    }

    public void SetNeutralizePenalty(StatType stat)
    {
        _neutralizerManager.SetNeutralizePenalty(stat);
    }

    public void AddAttackBonusEffect(StatModification statModification, AttackType attackType)
    {
        _bonusManager.AddAttackBonusEffect(statModification, attackType);
    }

    public void AddAttackPenaltyEffect(StatModification statModification, AttackType attackType)
    {
        _penaltyManager.AddAttackPenaltyEffect(statModification, attackType);
    }


    public void AddExtraDamage(int extraDamage)
    {
        _damageManager.AddExtraDamage(extraDamage);
    }

    public void AddAttackExtraDamage(int extraDamage, AttackType attackType)
    {
        _damageManager.AddAttackExtraDamage(extraDamage, attackType);
    }

    public void AddPercentDamageReduction(double percentDamageReduction)
    {
        _damageManager.AddPercentDamageReduction(percentDamageReduction);
    }

    public void AddAttackPercentDamageReduction(double percentDamageReduction, AttackType attackType)
    {
        _damageManager.AddAttackPercentDamageReduction(percentDamageReduction, attackType);
    }

    public void AddAbsoluteDamageReduction(int absoluteDamage)
    {
        _damageManager.AddAbsoluteDamageReduction(absoluteDamage);
    }
}