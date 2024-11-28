using Fire_Emblem.Model;
using Fire_Emblem.Model.EffectLogsGenerators;

namespace Fire_Emblem.EffectLogsGenerators;

public class NeutralizerEffectLogsGenerator : EffectLogsGenerator
{
    public NeutralizerEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        EffectInfo.NeutralizedBonusEffectsLogs.AddLogs(Unit.EffectLogsBeforeCombat);
        EffectInfo.NeutralizedPenaltyEffectsLogs.AddLogs(Unit.EffectLogsBeforeCombat);
    }
}