using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.GuaranteedfollowUp;

public class GuaranteedFollowUpEffect : Effect
{
    public GuaranteedFollowUpEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.GuaranteedFollowUpCount += 1;
    }
}