using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class StatReductionEffect : Effect
{
    private readonly double _percent;
    private readonly StatType[] _stats;

    public StatReductionEffect(Unit unitToApply, double percent, StatType[] stats, Priority priority) : base(
        unitToApply, priority)
    {
        _stats = stats;
        _percent = percent;
    }

    public override void Apply()
    {
        foreach (StatType stat in _stats)
        {
            ApplyStatReduction(stat);
        }
    }

    private void ApplyStatReduction(StatType stat)
    {
        int baseStatValue = UnitToApply.BaseStats.GetValue(stat);
        int penalty = Convert.ToInt32(Math.Floor(Math.Round(baseStatValue * _percent, 9)));
        StatModification statModification = new StatModification(stat, penalty);
        EffectInfoManager.AddPenalty(statModification);
    }
}