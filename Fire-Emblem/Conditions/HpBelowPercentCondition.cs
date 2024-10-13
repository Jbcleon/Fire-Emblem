using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Conditions;

public class HpBelowPercentCondition : ICondition
{
    private readonly Unit _unit;
    private readonly int _percent;

    public HpBelowPercentCondition(Unit unit, int percent)
    {
        _unit = unit;
        _percent = percent;
    }

    public bool Evaluate()
    {
        return _unit.CombatStats.GetValue(StatType.HP) <= _unit.BaseStats.GetValue(StatType.HP) * (_percent / 100.0);
    }
}