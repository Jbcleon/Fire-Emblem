using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class PenaltyEffect : AlterEffect
{
    public PenaltyEffect(Unit unitToApply, int change, List<StatType> stats) : base(unitToApply, change, stats)
    {
    }

    public override void Apply()
    {
        AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;

        foreach (StatType stat in Stats)
        {
            EffectInfoManager.AddPenalty(appliedEffectInfo, stat, Change);
        }
    }
}