using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly EffectCollection _primaryEffects;
    private readonly ICondition _primaryCondition;

    private readonly EffectCollection _damageEffects;
    private readonly ICondition _damageCondition;


    public Skill(EffectCollection primaryEffects, ICondition primaryCondition, EffectCollection damageEffects, ICondition damageCondition)
    {
        _primaryEffects = primaryEffects;
        _primaryCondition = primaryCondition;
        _damageEffects = damageEffects;
        _damageCondition = damageCondition;
    }


    public void  ApplyPrimaryEffects()
    {
        bool allConditionsMet = _primaryCondition.Evaluate();

        if (allConditionsMet)
        {
            _primaryEffects.ApplyEffects();
        }
    }

    public void  ApplyDamageEffects()
    {
        bool allConditionsMet = _damageCondition.Evaluate();

        if (allConditionsMet)
        {
            _damageEffects.ApplyEffects();
        }
    }

}