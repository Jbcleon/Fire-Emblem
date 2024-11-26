using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class FirstCombatCondition : ICondition
{
    private Unit _unit;

    public FirstCombatCondition(Unit unit)
    {
        _unit = unit;
    }


    public bool IsMet()
    {
        return _unit.FirstCombatStarting || _unit.FirstCombatCountering;
    }
}