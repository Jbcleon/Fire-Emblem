using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.PercentDamageReduction;

public class SpecificPercentReductionAllAttacks : Effect
{
    private readonly double _percent;

    public SpecificPercentReductionAllAttacks(Unit unitToApply, double percent, Priority priority) : base(unitToApply,
        priority)
    {
        _percent = percent;
    }

    public override void Apply()
    {
        EffectInfoManager.AddPercentDamageReduction(_percent);
    }
}