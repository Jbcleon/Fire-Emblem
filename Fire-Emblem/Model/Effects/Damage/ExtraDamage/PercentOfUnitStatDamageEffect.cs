using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class PercentOfUnitStatDamageEffect : Effect
{
    private readonly double _percent;
    private readonly StatType _statType;

    public PercentOfUnitStatDamageEffect(Unit unitToApply, StatType statType, double percent, Priority priority) :
        base(unitToApply, priority)
    {
        _statType = statType;
        _percent = percent;
    }

    public override void Apply()
    {
        int extraDamage = CalculateExtraDamage();
        EffectInfoManager.AddExtraDamage(extraDamage);
    }

    private int CalculateExtraDamage()
    {
        int unitStatValue = UnitToApply.CombatStats.GetValue(_statType);
        return (int)Math.Floor(unitStatValue * _percent);
    }
}