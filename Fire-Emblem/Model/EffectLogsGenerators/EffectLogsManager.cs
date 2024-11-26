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
}