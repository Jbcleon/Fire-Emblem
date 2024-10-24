using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage;

public class HpPercentDamageReductionEffect : Effect
{
    public HpPercentDamageReductionEffect(Unit unit, Priority priority) : base(unit, priority)
    {
    }

    public override void Apply()
    {
        int currentHpRival = UnitToApply.ActualRival.CombatStats.GetValue(StatType.HP);
        int maxHpRival = UnitToApply.ActualRival.BaseStats.GetValue(StatType.HP);

        double hpRivalPercent = (double)currentHpRival / maxHpRival * 100;


        int hpRivalPercentTruncated = (int)Math.Floor(hpRivalPercent);


        double damageReductionPercentage = hpRivalPercentTruncated / 2;

        double finalDamageReduction = Convert.ToInt32(Math.Floor(damageReductionPercentage)) / 100.0;


        EffectInfoManager.AddPercentDamageReduction(finalDamageReduction);
    }
}