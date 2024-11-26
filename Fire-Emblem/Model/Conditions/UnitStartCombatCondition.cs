using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class UnitStartCombatCondition : ICondition
{
    private readonly Unit _unit;

    public UnitStartCombatCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool IsMet()
    {
        return _unit.IsStarterUnit;
    }
}