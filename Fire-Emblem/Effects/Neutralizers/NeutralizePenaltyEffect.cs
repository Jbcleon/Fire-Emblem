using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Neutralizers;

public class NeutralizePenaltyEffect : NeutralizeEffect
{
    public NeutralizePenaltyEffect(Unit unitToApply, List<StatType> stats) : base(unitToApply, stats)
    {
    }

    public override void Apply()
    {
        AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;
        foreach (StatType stat in StatstoNeutralize)
        {
            EffectInfoManager.SetNeutralizePenalty(appliedEffectInfo, stat);
        }
    }
}