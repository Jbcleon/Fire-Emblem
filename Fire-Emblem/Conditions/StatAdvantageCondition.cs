using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class StatAdvantageCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;
    private readonly StatType _unitStatType;
    private readonly StatType _rivalStatType;

    public StatAdvantageCondition(Unit unit, Unit rival, StatType unitStatType, StatType rivalStatType)
    {
        _unit = unit;
        _rival = rival;
        _unitStatType = unitStatType;
        _rivalStatType = rivalStatType;
    }

    public bool Evaluate()
    {
        return _unit.CombatStats.GetValue(_unitStatType) > _rival.CombatStats.GetValue(_rivalStatType);
    }
}
