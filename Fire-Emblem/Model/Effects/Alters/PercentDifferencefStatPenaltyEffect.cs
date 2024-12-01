using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Model.Effects.Alters;

public class PercentDifferencefStatPenaltyEffect : AlterEffect
{
    private StatType _statDifference;

    public PercentDifferencefStatPenaltyEffect(Unit unitToApply, int change, StatType[] stats, Priority priority,
        StatType statDifference) : base(unitToApply, change, stats, priority)
    {
        _statDifference = statDifference;
    }

    public override void Apply()
    {
        const double percent = 0.8;
        const int maxPenalty = 8;

        foreach (StatType stat in Stats)
        {
            int penalty = CalculatePenalty(percent, maxPenalty);
            ApplyPenalty(stat, penalty);
        }
    }

    private int CalculatePenalty(double percent, int maxPenalty)
    {
        int rivalStatBase = UnitToApply.BaseStats.GetValue(_statDifference);
        int unitStatBase = UnitToApply.ActualRival.BaseStats.GetValue(_statDifference);
        int difference = unitStatBase - rivalStatBase;

        if (difference < 0)
        {
            return 0;
        }

        int penalty = Convert.ToInt32(Math.Floor(difference * percent));
        return Math.Min(penalty, maxPenalty);
    }

    private void ApplyPenalty(StatType stat, int penalty)
    {
        StatModification statModification = new StatModification(stat, penalty);
        EffectInfoManager.AddPenalty(statModification);
    }
}