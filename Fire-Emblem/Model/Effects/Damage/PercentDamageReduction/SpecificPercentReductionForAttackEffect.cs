using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.PercentDamageReduction;

public class SpecificPercentReductionForAttackEffect : Effect
{
    private readonly AttackType _attackType;
    private readonly double _percent;

    public SpecificPercentReductionForAttackEffect(Unit unitToApply, double percent, AttackType attackType,
        Priority priority) :
        base(unitToApply, priority)
    {
        _percent = percent;
        _attackType = attackType;
    }

    public override void Apply()
    {
        EffectInfoManager.AddAttackPercentDamageReduction(_percent, _attackType);
    }
}