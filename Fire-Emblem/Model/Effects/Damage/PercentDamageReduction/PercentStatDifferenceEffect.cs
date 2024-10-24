using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.PercentDamageReduction;

public class PercentStatDifferenceEffect : Effect
{
    private const double MaxReduction = 0.40;

    private readonly StatType _statType;

    public PercentStatDifferenceEffect(Unit unitToApply, StatType statType, Priority priority) : base(unitToApply,
        priority)
    {
        _statType = statType;
    }

    public override void Apply()
    {
        int unitStatValue = UnitToApply.CombatStats.GetValue(_statType);
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_statType);
        int difference = unitStatValue - rivalStatValue;
        double damageReductionPercentage = (difference * 4) / 100.0;
        double finalDamageReduction = Math.Min(damageReductionPercentage, MaxReduction);
        EffectInfoManager.AddPercentDamageReduction(finalDamageReduction);
    }
}