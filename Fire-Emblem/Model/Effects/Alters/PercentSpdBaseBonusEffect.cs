using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class PercentSpdBaseBonusEffect : AlterEffect
{
    public PercentSpdBaseBonusEffect(Unit unitToApply, int percent, StatType[] stats, Priority priority) : base(
        unitToApply, percent, stats, priority)
    {
    }

    public override void Apply()
    {
        double percent = Change / 100.0;
        foreach (StatType stat in Stats)
        {
            StatModification statModification = new StatModification(stat,
                Convert.ToInt32(Math.Floor(UnitToApply.BaseStats.GetValue(StatType.Spd) * percent)));
            EffectInfoManager.AddBonus(statModification);
        }
    }
}