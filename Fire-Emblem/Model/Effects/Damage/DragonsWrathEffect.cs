using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage;

public class DragonsWrathEffect : Effect
{
    private readonly double _percentage;
    private readonly StatType _rivalStat;
    private readonly StatType _unitStat;

    public DragonsWrathEffect(Unit unitToApply, StatType unitStat, StatType rivalStat, double percentage,
        Priority priority)
        : base(unitToApply, priority)
    {
        _unitStat = unitStat;
        _rivalStat = rivalStat;
        _percentage = percentage;
    }

    public override void Apply()
    {
        int extraDamage = CalculateExtraDamage();
        if (extraDamage > 0)
        {
            EffectInfoManager.AddAttackExtraDamage(extraDamage, AttackType.FirstAttack);
        }
    }

    private int CalculateExtraDamage()
    {
        int unitStatValue = UnitToApply.CombatStats.GetValue(_unitStat);
        int rivalStatValue = UnitToApply.ActualRival.CombatStats.GetValue(_rivalStat);
        int difference = unitStatValue - rivalStatValue;

        if (difference > 0)
        {
            return (int)(difference * _percentage);
        }

        return 0;
    }
}