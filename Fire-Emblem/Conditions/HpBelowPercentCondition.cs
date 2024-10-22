using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class HpBelowPercentCondition : ICondition
{
    private readonly int _percent;
    private readonly Unit _unit;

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