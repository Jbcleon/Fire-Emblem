using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Skill
{
    private readonly EffectCollection _primaryEffects;
    private readonly ConditionCollection _primaryConditions;

    private readonly EffectCollection _damageEffects;
    private readonly ConditionCollection _damageConditions;


    public Skill(EffectCollection primaryEffects, ConditionCollection primaryConditions, EffectCollection damageEffects, ConditionCollection damageConditions)
    {
        _primaryEffects = primaryEffects;
        _primaryConditions = primaryConditions;
        _damageEffects = damageEffects;
        _damageConditions = damageConditions;
    }


    public void  ApplyPrimaryEffects()
    {
        bool allConditionsMet = _primaryConditions.EvaluateAllConditions();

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