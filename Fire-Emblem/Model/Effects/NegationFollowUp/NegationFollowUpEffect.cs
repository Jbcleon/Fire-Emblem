using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.NegationFollowUp;

public class NegationFollowUpEffect : Effect
{

    public NegationFollowUpEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.NegationFollowUpCount += 1;
    }
}