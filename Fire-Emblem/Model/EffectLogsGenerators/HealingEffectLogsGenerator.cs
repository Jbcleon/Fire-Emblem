using Fire_Emblem.EffectLogsGenerators;

namespace Fire_Emblem.Model.EffectLogsGenerators;

public class HealingEffectLogsGenerator : EffectLogsGenerator
{
    public HealingEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        LogIfNonZero(EffectInfo.PercentOfHealing,
            $"{UnitName} recuperará HP igual al {Math.Round(EffectInfo.PercentOfHealing * 100)}% del daño realizado en cada ataque");
    }

    private void LogIfNonZero(double value, string message)
    {
        if (value != 0)
        {
            Unit.EffectLogs.AddLog(message);
        }
    }
}