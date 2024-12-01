using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class HpAboveAmountCondition : ICondition
{
    private readonly int _amount;
    private readonly Unit _unit;

    public HpAboveAmountCondition(Unit unit, int amount)
    {
        _unit = unit;
        _amount = amount;
    }

    public bool IsMet()
    {
        return _unit.InitialCombatStats.GetValue(StatType.HP) >= _amount;
    }
}