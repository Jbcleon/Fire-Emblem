namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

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