using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public class PercentOfRivalStatDamageEffect : Effect
{
    private readonly double _percent;
    private readonly StatType _statType;

    public PercentOfRivalStatDamageEffect(Unit unitToApply, StatType statType, double percent, Priority priority) :
        base(unitToApply, priority)
    {
        _statType = statType;
        _percent = percent;
    }

    public override void Apply()
    {
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_statType);
        int extraDamage = (int)Math.Floor(rivalStatValue * _percent);
        EffectInfoManager.AddExtraDamage(extraDamage);
    }
}