using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.NeutralizeGuaranteedFollowUp;

public class NeutralizeGuaranteedFollowUpEffect : Effect
{
    public NeutralizeGuaranteedFollowUpEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.NeutralizeGuaranteedFollowUp = true;
    }
}