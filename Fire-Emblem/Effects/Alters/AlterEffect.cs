using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public abstract class AlterEffect : Effect
{
    protected int Change;
    protected List<StatType> Stats;

    protected AlterEffect(Unit unitToApply, int change, List<StatType> stats, Priority priority) : base(unitToApply,
        priority)
    {
        Change = change;
        Stats = stats;
    }
}