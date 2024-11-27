using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.AbsoluteDamageReduction;

public class AbsoluteDamageReductionEffect : Effect
{
    private readonly int _value;

    public AbsoluteDamageReductionEffect(Unit unitToApply, int value, Priority priority) : base(unitToApply, priority)
    {
        _value = value;
    }

    public override void Apply()
    {
        EffectInfoManager.AddAbsoluteDamageReduction(_value);
    }
}