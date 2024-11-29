using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class SumStatsAdvantageCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;

    public SumStatsAdvantageCondition(Unit unit, Unit rival)
    {
        _unit = unit;
        _rival = rival;
    }

    public bool IsMet()
    {

        int spdUnit = _unit.CombatStats.GetValue(StatType.Spd);
        int resUnit = _unit.CombatStats.GetValue(StatType.Res);

        int spdRival = _rival.CombatStats.GetValue(StatType.Spd);
        int resRival = _rival.CombatStats.GetValue(StatType.Res);

       return spdUnit + resUnit > spdRival + resRival;
    }
}