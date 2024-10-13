using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class HpAdvantageCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;
    private readonly int _advantage;

    public HpAdvantageCondition(Unit unit, Unit rival, int advantage)
    {
        _unit = unit;
        _rival = rival;
        _advantage = advantage;
    }

    public bool Evaluate()
    {
        return _unit.CombatStats.GetValue(StatType.HP) >= (_rival.CombatStats.GetValue(StatType.HP) + _advantage);
    }
}