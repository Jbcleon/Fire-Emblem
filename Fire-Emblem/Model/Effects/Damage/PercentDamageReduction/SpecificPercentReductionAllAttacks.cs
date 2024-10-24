using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.PercentDamageReduction;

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