using Fire_Emblem.Model;
using Fire_Emblem.Model.EffectLogsGenerators;

namespace Fire_Emblem.EffectLogsGenerators;

public class EffectLogsManager
{
    private readonly List<Unit> _units;

    public EffectLogsManager(Unit startingUnit, Unit counteringUnit)
    {
        _units = new List<Unit> { startingUnit, counteringUnit };
    }


    public void GenerateAlterEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            AlterEffectLogsGenerator alterEffectLogsGenerator = new AlterEffectLogsGenerator(unit);
            alterEffectLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateNeutralizerEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectLogsGenerator neutralizerLogsGenerator = new NeutralizerEffectLogsGenerator(unit);
            neutralizerLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateDamageEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            DamageEffectLogsGenerator damageEffectLogsGenerator = new DamageEffectLogsGenerator(unit);
            damageEffectLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateHealingEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            HealingEffectLogsGenerator healingEffectLogsGenerator = new HealingEffectLogsGenerator(unit);
            healingEffectLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateCounterAttackEffectLogs()
    {
        int indexCounteringUnit = 1;
        Unit counteringUnit = _units[indexCounteringUnit];
        CounterAttackEffectLogsGenerator counterAttackEffectLogsGenerator =
            new CounterAttackEffectLogsGenerator(counteringUnit);
        counterAttackEffectLogsGenerator.GenerateLogs();
    }

    public void GenerateGuaranteedFollowUpEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            GuaranteedFollowUpLogsGenerator guaranteedFollowUpLogsGenerator = new GuaranteedFollowUpLogsGenerator(unit);
            guaranteedFollowUpLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateNegationFollowUpEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            NegationFollowUpLogsGenerator negationFollowUpLogsGenerator = new NegationFollowUpLogsGenerator(unit);
            negationFollowUpLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateNeutralizeGuaranteedFollowUpEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            NeutralizeGuaranteedFollowUpLogsGenerator guaranteedFollowUpLogsGenerator =
                new NeutralizeGuaranteedFollowUpLogsGenerator(unit);
            guaranteedFollowUpLogsGenerator.GenerateLogs();
        }
    }

    public void GenerateNeutralizeNegationFollowUpEffectLogs()
    {
        foreach (Unit unit in _units)
        {
            NeutralizeNegationFollowUpLogsGenerator negationFollowUpLogsGenerator =
                new NeutralizeNegationFollowUpLogsGenerator(unit);
            negationFollowUpLogsGenerator.GenerateLogs();
        }
    }
}