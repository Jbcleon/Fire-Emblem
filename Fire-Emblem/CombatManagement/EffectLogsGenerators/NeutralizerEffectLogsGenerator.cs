namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

public class NeutralizerEffectLogsGenerator : EffectLogsGenerator
{
    public NeutralizerEffectLogsGenerator(Unit unit) : base(unit)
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