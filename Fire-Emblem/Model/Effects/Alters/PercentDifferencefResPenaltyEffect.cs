using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Model.Effects.Alters;

public class PercentDifferencefResPenaltyEffect : AlterEffect
{
    public PercentDifferencefResPenaltyEffect(Unit unitToApply, int change, StatType[] stats, Priority priority) : base(unitToApply, change, stats, priority)
    {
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
        int rivalResBase = UnitToApply.BaseStats.GetValue(StatType.Res);
        int unitResBase = UnitToApply.ActualRival.BaseStats.GetValue(StatType.Res);
        int difference = unitResBase - rivalResBase;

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