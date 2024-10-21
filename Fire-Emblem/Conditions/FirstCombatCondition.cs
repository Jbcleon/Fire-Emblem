namespace Fire_Emblem.Conditions;

public class FirstCombatCondition : ICondition
{

    private Unit _unit;

    public FirstCombatCondition(Unit unit)
    {
        _unit = unit;
    }


    public bool Evaluate()
    {
        return _unit.FirstCombatStarting || _unit.FirstCombatCountering;
    }
}