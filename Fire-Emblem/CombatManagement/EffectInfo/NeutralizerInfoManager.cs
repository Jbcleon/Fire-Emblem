using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectInfo;

public class NeutralizerInfoManager
{

    private readonly AppliedEffectInfo _appliedEffectInfo;

    public NeutralizerInfoManager(AppliedEffectInfo appliedEffectInfo)
    {
        _appliedEffectInfo = appliedEffectInfo;
    }

    public void SetNeutralizeBonus(StatType stat)
    {
        _appliedEffectInfo.NeutralizedBonus.SetNeutralizedStat(stat);
    }

    public void SetNeutralizePenalty(StatType stat)
    {
        _appliedEffectInfo.NeutralizedPenalty.SetNeutralizedStat(stat);
    }


}