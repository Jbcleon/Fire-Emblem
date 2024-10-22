using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public class HalfLostHpDamageEffect : ExtraDamage
{
    public HalfLostHpDamageEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int maxHp = UnitToApply.BaseStats.GetValue(StatType.HP);
        int currentHp = UnitToApply.CombatStats.GetValue(StatType.HP);

        int lostHp = maxHp - currentHp;

        int extraDamage = lostHp / 2;
        EffectInfoManager.AddExtraDamage(extraDamage);
    }
}