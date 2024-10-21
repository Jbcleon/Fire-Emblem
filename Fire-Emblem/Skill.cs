using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly ConditionEffectPairList _primaryConditionEffectPairs;
    private readonly ConditionEffectPairList _damageConditionEffectPairs;

    public Skill(ConditionEffectPairList primaryConditionEffectPairs, ConditionEffectPairList damageConditionEffectPairs)
    {
        _primaryConditionEffectPairs = primaryConditionEffectPairs;
        _damageConditionEffectPairs = damageConditionEffectPairs;
    }

    public void ApplyPrimaryEffects()
    {
        _primaryConditionEffectPairs.ApplyAll();
    }

    public void ApplyDamageEffects()
    {
        _damageConditionEffectPairs.ApplyAll();
    }
}
