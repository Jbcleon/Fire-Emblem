using Fire_Emblem.CombatManagement.EffectLogsGenerators;
using Fire_Emblem.CombatManagement.Processors;

namespace Fire_Emblem.CombatManagement.SkillAppliers;

public class NeutralizerEffectApplier : SkillApplier
{
    public NeutralizerEffectApplier(Unit firstUnit, Unit secondUnit) : base(firstUnit, secondUnit)
    {
    }

    public override void Apply()
    {
        foreach (Unit unit in _units)
        {
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
        }

        GenerateLogs();
    }

    protected override void GenerateLogs()
    {
        foreach (Unit unit in _units)
        {
            EffectLogsGenerator effectLogsGenerator = new NeutralizerEffectLogsesGenerator(unit);
            effectLogsGenerator.GenerateLogs();
        }
    }
}