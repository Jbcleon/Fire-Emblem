using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class LunarBraceEffect : Fire_Emblem.Effects.Damage.ExtraDamage.ExtraDamage
{
    private readonly double _damagePercent = 0.3;

    public LunarBraceEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int extraDamage = CalculateExtraDamage();
        EffectInfoManager.AddExtraDamage(extraDamage);
    }

    private int CalculateExtraDamage()
    {
        int rivalDef = UnitToApply.ActualRival.CombatStats.GetValue(StatType.Def);
        return (int)(rivalDef * _damagePercent);
    }
}