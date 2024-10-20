using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly EffectCollection _primaryEffects;
    private readonly ICondition _primaryCondition;

    private readonly EffectCollection _damageEffects;
    private readonly ConditionCollection _damageConditions;


    public Skill(EffectCollection primaryEffects, ICondition primaryCondition, EffectCollection damageEffects, ConditionCollection damageConditions)
    {
        _primaryEffects = primaryEffects;
        _primaryCondition = primaryCondition;
        _damageEffects = damageEffects;
        _damageConditions = damageConditions;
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
        bool allConditionsMet = _damageConditions.EvaluateAllConditions();

        if (allConditionsMet)
        {
            _damageEffects.ApplyEffects();
        }
    }

}