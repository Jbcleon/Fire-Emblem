using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class ExtraDamageOfPercentRivalStatEffect : Effect
{
    private readonly double _percent;
    private readonly StatType _statType;

    public ExtraDamageOfPercentRivalStatEffect(Unit unitToApply, StatType statType, double percent, Priority priority) :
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
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_statType);
        return (int)Math.Floor(rivalStatValue * _percent);
    }
}