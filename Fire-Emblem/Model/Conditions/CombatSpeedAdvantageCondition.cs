using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class CombatSpeedAdvantageCondition : ICondition
{

    private readonly Unit _unit;
    private readonly Unit _rival;
    public CombatSpeedAdvantageCondition(Unit unit, Unit rival)
    {
        _unit = unit;
        _rival = rival;

    }
    public bool IsMet()
    {
        return _unit.CombatStats.GetValue(StatType.Spd) >= _rival.CombatStats.GetValue(StatType.Spd) + 5;
    }
}