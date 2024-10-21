using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public class PercentOfRivalStatDamageEffect : Effect
{
    private readonly StatType _statType;
    private readonly double _percent;

    public PercentOfRivalStatDamageEffect(Unit unitToApply, StatType statType, double percent) : base(unitToApply)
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
