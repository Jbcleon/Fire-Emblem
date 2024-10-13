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

        foreach (StatType stat in Stats)
        {
            StatModification statModification = new StatModification(stat, Change);
            EffectInfoManager.AddPenalty(statModification);
        }
    }
}