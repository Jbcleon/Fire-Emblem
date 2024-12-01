using Fire_Emblem.Conditions;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Healings;

public class HealingAfterCombatEffect : Effect
{
    private int _hpExtra;

    public HealingAfterCombatEffect(Unit unitToApply, Priority priority, int hpExtra) : base(unitToApply, priority)
    {
        _hpExtra = hpExtra;
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.HpChangeAfterCombat += _hpExtra;
    }
}