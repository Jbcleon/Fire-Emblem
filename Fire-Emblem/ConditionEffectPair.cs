using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;

namespace Fire_Emblem;

public class ConditionEffectPair
{
    private readonly ICondition _condition;
    private readonly EffectCollection _effects;

    public ConditionEffectPair(ICondition condition, EffectCollection effects)
    {
        _condition = condition;
        _effects = effects;
    }

    public void Apply()
    {
        if (_condition.Evaluate())
        {
            _effects.ApplyEffects();
        }
    }
}