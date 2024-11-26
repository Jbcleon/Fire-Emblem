using Fire_Emblem.Model;

namespace Fire_Emblem.EffectLogsGenerators;

public class NeutralizerEffectLogsGenerator : EffectLogsGenerator
{
    public NeutralizerEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        EffectInfo.NeutralizedBonusEffectsLogs.AddLogs(Unit.EffectLogs);
        EffectInfo.NeutralizedPenaltyEffectsLogs.AddLogs(Unit.EffectLogs);
    }
}