using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.NeutralizeNegationCounterAttack;

public class NeutralizeNegationCounterAttackEffect : Effect
{
    public NeutralizeNegationCounterAttackEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.NeutralizeDeniedCounterAttack = true;
    }
}