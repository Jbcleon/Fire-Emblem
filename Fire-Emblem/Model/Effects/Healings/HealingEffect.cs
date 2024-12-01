using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Healings;

public class HealingEffect : Effect
{
    private readonly double _percentOfHealing;

    public HealingEffect(Unit unitToApply, Priority priority, double percentOfHealing) : base(unitToApply, priority)
    {
        _percentOfHealing = percentOfHealing;
    }

    public override void Apply()
    {
        AppliedEffectInfo effectInfo = UnitToApply.AppliedEffectInfo;
        effectInfo.PercentOfHealing += _percentOfHealing;
    }
}