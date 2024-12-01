using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.NegationCounterAttack;

public class NegationCounterAttackEffect : Effect
{
    public NegationCounterAttackEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.DeniedCounterAttack = true;
    }
}