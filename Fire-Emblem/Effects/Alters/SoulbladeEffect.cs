using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class SoulbladeEffect : Effect
{
    public SoulbladeEffect(Unit unit) : base(unit)
    {
    }

    public override void Apply()
    {
        int defBase = UnitToApply.BaseStats.GetValue(StatType.Def);
        int resBase = UnitToApply.BaseStats.GetValue(StatType.Res);

        int average = (defBase + resBase) / 2;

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