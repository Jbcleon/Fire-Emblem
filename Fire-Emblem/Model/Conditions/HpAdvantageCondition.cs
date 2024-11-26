using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class HpAdvantageCondition : ICondition
{
    private readonly int _advantage;
    private readonly Unit _rival;
    private readonly Unit _unit;

    public HpAdvantageCondition(Unit unit, Unit rival, int advantage)
    {
        _unit = unit;
        _rival = rival;
        _advantage = advantage;
    }

    public bool IsMet()
    {
        return _unit.CombatStats.GetValue(StatType.HP) >= (_rival.CombatStats.GetValue(StatType.HP) + _advantage);
    }
}