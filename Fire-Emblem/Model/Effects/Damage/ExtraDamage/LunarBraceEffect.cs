using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public class LunarBraceEffect : ExtraDamage
{
    private readonly double _damagePercent = 0.3;

    public LunarBraceEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int rivalDef = UnitToApply.ActualRival.CombatStats.GetValue(StatType.Def);

        int extraDamage = (int)(rivalDef * _damagePercent);

        EffectInfoManager.AddExtraDamage(extraDamage);
    }
}