using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Neutralizers;

public abstract class NeutralizeEffect : Effect
{
    protected readonly List<StatType> StatstoNeutralize;

    protected NeutralizeEffect(Unit unitToApply, List<StatType> stats, Priority priority) : base(unitToApply, priority)
    {
        StatstoNeutralize = stats;
    }
}