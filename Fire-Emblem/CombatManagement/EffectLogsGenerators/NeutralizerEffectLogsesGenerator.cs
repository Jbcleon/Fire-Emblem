namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

public class NeutralizerEffectLogsesGenerator : EffectLogsGenerator
{
    public NeutralizerEffectLogsesGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        IEnumerable<string> logs = EffectInfo.NeutralizedBonusEffectsMessages.GetMessages()
            .Concat(EffectInfo.NeutralizedPenaltyEffectsMessages.GetMessages());

        foreach (string log in logs)
        {
            Unit.EffectLogs.AddLog($"{log}");
        }
    }
}