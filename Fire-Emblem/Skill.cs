using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly EffectCollection _effects;
    private readonly ConditionCollection _conditions;

    public Skill(EffectCollection effects, ConditionCollection conditions)
    {
        _effects = effects;
        _conditions = conditions;
    }


    public void Apply()
    {
        bool allConditionsMet = _conditions.EvaluateAllConditions();

        if (allConditionsMet)
        {
            foreach (Effect effect in _effects.GetEffects())
            {
                effect.Apply();
            }
        }
    }
}