using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.AfterCombat;

public class DamageAfterCombatEffect : Effect
{
    private int _damage;

    public DamageAfterCombatEffect(Unit unitToApply, Priority priority, int damage) : base(unitToApply, priority)
    {
        _damage = damage;
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.HpChangeAfterCombat -= _damage;
    }
}