using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.BeforeCombat;

public class DamageBeforeCombatEffect : Effect
{
    private int _amount;

    public DamageBeforeCombatEffect(Unit unitToApply, Priority priority, int amount) : base(unitToApply, priority)
    {
        _amount = amount;
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.DamageBeforeCombat += _amount;
    }
}