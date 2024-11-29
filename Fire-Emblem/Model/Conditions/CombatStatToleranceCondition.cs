using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class CombatStatToleranceCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;
    private readonly StatType _statType;
    private readonly int _tolerance;

    public CombatStatToleranceCondition(Unit unit, Unit rival, StatType statType, int tolerance)
    {
        _unit = unit;
        _rival = rival;
        _statType = statType;
        _tolerance = tolerance;
    }

    public bool IsMet()
    {
        return _unit.CombatStats.GetValue(_statType) >= _rival.CombatStats.GetValue(_statType) - _tolerance;
    }
}