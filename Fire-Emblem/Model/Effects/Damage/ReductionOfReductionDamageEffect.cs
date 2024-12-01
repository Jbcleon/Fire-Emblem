using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage;

public class ReductionOfReductionDamageEffect : Effect
{
    private readonly double _percentReduction;

    public ReductionOfReductionDamageEffect(Unit unitToApply, Priority priority, double percentReduction) : base(
        unitToApply, priority)
    {
        _percentReduction = percentReduction;
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.ReductionOfDamageReductionPercent *= _percentReduction;
    }
}