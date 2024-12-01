using Fire_Emblem.EffectLogsGenerators;

namespace Fire_Emblem.Model.EffectLogsGenerators;

public class CounterAttackEffectLogsGenerator : EffectLogsGenerator
{
    public CounterAttackEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        if (EffectInfo is { DeniedCounterAttack: true, NeutralizeDeniedCounterAttack: false })
        {
            string message = $"{UnitName} no podrá contraatacar";
            Unit.EffectLogsBeforeCombat.AddLog(message);
            return;
        }

        if (EffectInfo is { DeniedCounterAttack: true, NeutralizeDeniedCounterAttack: true })
        {
            string message = $"{UnitName} neutraliza los efectos que previenen sus contraataques";
            Unit.EffectLogsBeforeCombat.AddLog(message);
        }
    }
}