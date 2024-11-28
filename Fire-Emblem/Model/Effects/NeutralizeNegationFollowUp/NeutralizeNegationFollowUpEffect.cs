using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.NeutralizeNegationFollowUp;

public class NeutralizeNegationFollowUpEffect : Effect
{
    public NeutralizeNegationFollowUpEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        UnitToApply.AppliedEffectInfo.NeutralizeNegationFollowUp = true;
    }
}