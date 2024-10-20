using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class StatAdvantageCondition : ICondition
{

    private readonly Unit _unit;
    private readonly Unit _rival;
    private readonly StatType _statType;

    public StatAdvantageCondition(Unit unit, Unit rival, StatType statType)
    {
        _unit = unit;
        _rival = rival;
        _statType = statType;
    }
    public bool Evaluate()
    {
        return _unit.CombatStats.GetValue(_statType) > _rival.CombatStats.GetValue(_statType);
    }
}