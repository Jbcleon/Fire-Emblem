namespace Fire_Emblem.Conditions;

public class MostRecentOpponentCondition : ICondition
{
    private readonly Unit _unit;

    public MostRecentOpponentCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool Evaluate()
    {
        return _unit.LastRival == _unit.ActualRival;
    }
}