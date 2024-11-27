using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Alters;

public class AlterStatBaseEffect : AlterEffect
{
    public AlterStatBaseEffect(Unit unitToApply, int change, StatType[] stats, Priority priority) : base(
        unitToApply, change, stats, priority)
    {
    }

    public override void Apply()
    {
        foreach (StatType stat in Stats)
        {
            UnitToApply.BaseStats.AddAmountToValue(stat, Change);
        }
    }
}