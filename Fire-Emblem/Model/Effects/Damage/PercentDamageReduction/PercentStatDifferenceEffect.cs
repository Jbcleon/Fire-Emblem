using Fire_Emblem.Controller;
using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Model.Effects.Damage.PercentDamageReduction;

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
        double finalDamageReduction = CalculateDamageReduction();
        EffectInfoManager.AddPercentDamageReduction(finalDamageReduction);
    }

    private double CalculateDamageReduction()
    {
        int unitStatValue = UnitToApply.CombatStats.GetValue(_statType);
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_statType);
        int difference = unitStatValue - rivalStatValue;
        double damageReductionPercentage = (difference * 4) / 100.0;
        return Math.Min(damageReductionPercentage, MaxReduction);
    }
}