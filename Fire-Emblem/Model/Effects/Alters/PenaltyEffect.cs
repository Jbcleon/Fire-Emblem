using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Alters;

public class PenaltyEffect : AlterEffect
{
    public PenaltyEffect(Unit unitToApply, int change, StatType[] stats, Priority priority) : base(unitToApply,
        change, stats, priority)
    {
    }

    public override void Apply()
    {
        foreach (StatType stat in Stats)
        {
            StatModification statModification = new StatModification(stat, Change);
            EffectInfoManager.AddPenalty(statModification);
        }
    }
}