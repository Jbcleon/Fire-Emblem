namespace Fire_Emblem.Conditions;

public class AdvantageCondition : ICondition
{

    private readonly Unit _unit;

    public AdvantageCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool Evaluate()
    {
        return _unit.WeaponAdvantage;
    }
}