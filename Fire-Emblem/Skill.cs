namespace Fire_Emblem;

public class Skill
{
    private readonly ConditionEffectPairList _damageConditionEffectPairs;
    private readonly ConditionEffectPairList _finallyConditionEffectPairs;
    private readonly ConditionEffectPairList _primaryConditionEffectPairs;

    public Skill(ConditionEffectPairList primaryConditionEffectPairs,
        ConditionEffectPairList damageConditionEffectPairs, ConditionEffectPairList finallyConditionEffectPairs)
    {
        _primaryConditionEffectPairs = primaryConditionEffectPairs;
        _damageConditionEffectPairs = damageConditionEffectPairs;
        _finallyConditionEffectPairs = finallyConditionEffectPairs;
    }

    public void ApplyPrimaryEffects()
    {
        _primaryConditionEffectPairs.ApplyAll();
    }

    public void ApplyDamageEffects()
    {
        _damageConditionEffectPairs.ApplyAll();
    }

    public void ApplyFinalyEffects()
    {
        _finallyConditionEffectPairs.ApplyAll();
    }
}