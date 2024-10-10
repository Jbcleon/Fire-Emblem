namespace Fire_Emblem.Conditions;

public class UnitStartCombatCondition : ICondition
{
    private readonly Unit _unit;

    public UnitStartCombatCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool Evaluate()
    {
        return _unit.IsStarterUnit;
    }
}