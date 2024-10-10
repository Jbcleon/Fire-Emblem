using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly List<Effect> _effects;
    private readonly List<ICondition> _conditions;

    public Skill(List<Effect> effects, List<ICondition> conditions)
    {
        _effects = effects;
        _conditions = conditions;
    }


    public void Apply()
    {
        bool allConditionsMet = _conditions.All(condition => condition.Evaluate());

        if (allConditionsMet)
        {
            foreach (Effect effect in _effects)
            {
                effect.Apply();
            }
        }
    }
}