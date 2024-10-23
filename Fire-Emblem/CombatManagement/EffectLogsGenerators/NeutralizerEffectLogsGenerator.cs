namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

public class NeutralizerEffectLogsGenerator : EffectLogsGenerator
{
    public NeutralizerEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        EffectInfo.NeutralizedBonusEffectsMessages.AddLogs(Unit.EffectLogs);
        EffectInfo.NeutralizedPenaltyEffectsMessages.AddLogs(Unit.EffectLogs);
    }
}