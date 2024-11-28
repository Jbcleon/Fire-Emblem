using Fire_Emblem.Conditions;

namespace Fire_Emblem.Model.Conditions;

public class HasUnitAttackedCondition : ICondition
{

    private Unit _unit;

    public HasUnitAttackedCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool IsMet()
    {
        return _unit.HasAttacked;
    }
}