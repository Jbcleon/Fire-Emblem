namespace Fire_Emblem;

public class Skill
{
    private readonly ConditionEffectPairList _damageConditionEffectPairs;
    private readonly ConditionEffectPairList _finallyDamageConditionEffectPairs;
    private readonly ConditionEffectPairList _primaryConditionEffectPairs;

    public Skill(ConditionEffectPairList primaryConditionEffectPairs,
        ConditionEffectPairList damageConditionEffectPairs, ConditionEffectPairList finallyDamageConditionEffectPairs)
    {
        _primaryConditionEffectPairs = primaryConditionEffectPairs;
        _damageConditionEffectPairs = damageConditionEffectPairs;
        _finallyDamageConditionEffectPairs = finallyDamageConditionEffectPairs;
    }

    public void ApplyPrimaryEffects()
    {
        _primaryConditionEffectPairs.ApplyAll();
    }

    public void ApplyDamageEffects()
    {
        _damageConditionEffectPairs.ApplyAll();
    }

    public void ApplyFinallyDamageEffects()
    {
        _finallyDamageConditionEffectPairs.ApplyAll();
    }
}