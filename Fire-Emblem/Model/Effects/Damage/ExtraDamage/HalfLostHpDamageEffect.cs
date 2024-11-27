using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class HalfLostHpDamageEffect : Fire_Emblem.Effects.Damage.ExtraDamage.ExtraDamage
{
    public HalfLostHpDamageEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int extraDamage = CalculateExtraDamage();
        EffectInfoManager.AddExtraDamage(extraDamage);
    }

    private int CalculateExtraDamage()
    {
        int maxHp = UnitToApply.BaseStats.GetValue(StatType.HP);
        int currentHp = UnitToApply.CombatStats.GetValue(StatType.HP);
        int lostHp = maxHp - currentHp;
        return lostHp / 2;
    }
}