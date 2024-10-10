using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class HpFullCondition : ICondition
{
    private readonly Unit _unit;

    public HpFullCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool Evaluate()
    {
        return _unit.CombatStats[StatType.HP] == _unit.BaseStats[StatType.HP];
    }
}