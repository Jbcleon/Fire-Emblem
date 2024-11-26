using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class MostRecentOpponentCondition : ICondition
{
    private readonly Unit _unit;

    public MostRecentOpponentCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool IsMet()
    {
        return _unit.LastRival == _unit.ActualRival;
    }
}