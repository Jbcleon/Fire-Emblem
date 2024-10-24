using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class StatReductionEffect : Effect
{
    private readonly double _percent;
    private readonly List<StatType> _stats;

    public StatReductionEffect(Unit unitToApply, double percent, List<StatType> stats, Priority priority) : base(
        unitToApply, priority)
    {
        _stats = stats;
        _percent = percent;
    }

    public override void Apply()
    {
        foreach (StatType stat in _stats)
        {
            int baseStatValue = UnitToApply.BaseStats.GetValue(stat);
            int penalty = Convert.ToInt32(Math.Floor(Math.Round(baseStatValue * _percent, 9)));
            StatModification statModification = new StatModification(stat, penalty);
            EffectInfoManager.AddPenalty(statModification);
        }
    }
}