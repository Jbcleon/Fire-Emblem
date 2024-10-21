
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage;

public class DragonsWrathEffect : Effect
{
    private readonly StatType _unitStat;
    private readonly StatType _rivalStat;
    private readonly double _percentage;

    public DragonsWrathEffect(Unit unitToApply, StatType unitStat, StatType rivalStat, double percentage)
        : base(unitToApply)
    {
        _unitStat = unitStat;
        _rivalStat = rivalStat;
        _percentage = percentage;
    }

    public override void Apply()
    {
        int unitStatValue = UnitToApply.CombatStats.GetValue(_unitStat);
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_rivalStat);
        int difference = unitStatValue - rivalStatValue;

        if (difference > 0)
        {
            int extraDamage = (int)(difference * _percentage);
            EffectInfoManager.AddAttackExtraDamage(extraDamage, AttackType.FirstAttack);
        }
    }
}