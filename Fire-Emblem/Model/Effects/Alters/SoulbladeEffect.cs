using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class SoulbladeEffect : Effect
{
    public SoulbladeEffect(Unit unit, Priority priority) : base(unit, priority)
    {
    }

    public override void Apply()
    {
        int defBase = UnitToApply.BaseStats.GetValue(StatType.Def);
        int resBase = UnitToApply.BaseStats.GetValue(StatType.Res);

        int average = CalculateAverage(defBase, resBase);

        ApplyStatChanges(defBase, resBase, average);
    }

    private int CalculateAverage(int defBase, int resBase)
    {
        return (defBase + resBase) / 2;
    }

    private void ApplyStatChanges(int defBase, int resBase, int average)
    {
        int defChange = average - defBase;
        int resChange = average - resBase;

        ApplyStatChange(StatType.Def, defChange);
        ApplyStatChange(StatType.Res, resChange);
    }

    private void ApplyStatChange(StatType stat, int change)
    {
        StatModification statModification = new StatModification(stat, change);

        if (change > 0)
        {
            EffectInfoManager.AddBonus(statModification);
        }
        else if (change < 0)
        {
            statModification.SetValue(-change);
            EffectInfoManager.AddPenalty(statModification);
        }
    }
}