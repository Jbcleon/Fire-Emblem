using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Alters;

public abstract class AlterEffect : Effect
{
    protected int Change;
    protected StatType[] Stats;

    protected AlterEffect(Unit unitToApply, int change, StatType[] stats, Priority priority) : base(unitToApply,
        priority)
    {
        Change = change;
        Stats = stats;
    }
}