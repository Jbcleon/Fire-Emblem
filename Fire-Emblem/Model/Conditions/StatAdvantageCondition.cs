using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class StatAdvantageCondition : ICondition
{
    private readonly Unit _rival;
    private readonly StatType _rivalStatType;
    private readonly Unit _unit;
    private readonly StatType _unitStatType;

    public StatAdvantageCondition(Unit unit, Unit rival, StatType unitStatType, StatType rivalStatType)
    {
        _unit = unit;
        _rival = rival;
        _unitStatType = unitStatType;
        _rivalStatType = rivalStatType;
    }

    public bool IsMet()
    {
        return _unit.CombatStats.GetValue(_unitStatType) > _rival.CombatStats.GetValue(_rivalStatType);
    }
}