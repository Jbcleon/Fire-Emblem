using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class AlterStatBaseEffect : AlterEffect
{
    public AlterStatBaseEffect(Unit unitToApply, int change, List<StatType> stats) : base(unitToApply, change, stats)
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