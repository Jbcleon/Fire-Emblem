using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage;

public class DamageFromPercentDifferenceOfStatEffect : Effect
{
    private double _percent;
    private StatType _statType;

    public DamageFromPercentDifferenceOfStatEffect(Unit unitToApply, Priority priority, double percent,
        StatType statType) : base(unitToApply, priority)
    {
        _percent = percent;
        _statType = statType;
    }

    public override void Apply()
    {
        int unitstat = UnitToApply.CombatStats.GetValue(_statType);
        int rivalStat = UnitToApply.ActualRival.CombatStats.GetValue(_statType);
        int difference = unitstat - rivalStat;
        int extraDamage = Convert.ToInt32(Math.Floor(difference * _percent));
        extraDamage = Math.Clamp(extraDamage, 0, 7);

        EffectInfoManager.AddExtraDamage(extraDamage);
        EffectInfoManager.AddAbsoluteDamageReduction(extraDamage);
    }
}