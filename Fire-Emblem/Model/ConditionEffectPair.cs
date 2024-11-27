using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem;

public class ConditionEffectPair
{
    private readonly ICondition _condition;
    private readonly Effect _effect;

    public ConditionEffectPair(ICondition condition, Effect effect)
    {
        _condition = condition;
        _effect = effect;
    }

    public void Apply()
    {
        if (_condition.IsMet())
        {
            _effect.Apply();
        }
    }

    public Priority GetEffectPriority()
    {
        return _effect.GetPrority();
    }
}