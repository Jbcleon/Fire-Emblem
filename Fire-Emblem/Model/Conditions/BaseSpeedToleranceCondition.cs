using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class BaseSpeedToleranceCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;

    public BaseSpeedToleranceCondition(Unit unit, Unit rival)
    {
        _unit = unit;
        _rival = rival;
    }

    public bool IsMet()
    {
        return _unit.BaseStats.GetValue(StatType.Spd) >= _rival.BaseStats.GetValue(StatType.Spd) - 10;
    }
}