using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Neutralizers;

public class NeutralizePenaltyEffect : NeutralizeEffect
{
    public NeutralizePenaltyEffect(Unit unitToApply, StatType[] stats, Priority priority) : base(unitToApply, stats,
        priority)
    {
    }

    public override void Apply()
    {
        foreach (StatType stat in StatstoNeutralize)
        {
            EffectInfoManager.SetNeutralizePenalty(stat);
        }
    }
}