namespace Fire_Emblem.CombatManagement.EffectInfo;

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
        _appliedEffectInfo.PercentDamageReductionAllAttacks += percentDamageReduction;

    }

    public void AddAbsoluteDamageReduction(int absoluteDamage)
    {
        _appliedEffectInfo.AbsoluteDamageReduction += absoluteDamage;
    }



}