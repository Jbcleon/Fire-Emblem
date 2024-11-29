using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class SumStatsAdvantageCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;
    private StatType _firstStat;
    private StatType _secondStat;

    public SumStatsAdvantageCondition(Unit unit, Unit rival, StatType firstStat, StatType secondStat)
    {
        _unit = unit;
        _rival = rival;
        _firstStat = firstStat;
        _secondStat = secondStat;
    }

    public bool IsMet()
    {

        int firstStatUnit = _unit.CombatStats.GetValue(_firstStat);
        int secondStatUnit = _unit.CombatStats.GetValue(_secondStat);

        int firstStatRival = _rival.CombatStats.GetValue(_firstStat);
        int secondStatRival = _rival.CombatStats.GetValue(_secondStat);

       return firstStatUnit + secondStatUnit > firstStatRival + secondStatRival;
    }
}