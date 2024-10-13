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
        return _unit.CombatStats.GetValue(StatType.HP) == _unit.BaseStats.GetValue(StatType.HP);
    }
}