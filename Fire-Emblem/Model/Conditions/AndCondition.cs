namespace Fire_Emblem.Conditions;

public class AndCondition : ICondition
{
    private readonly ICondition[] _conditions;

    public AndCondition(ICondition[] conditions)
    {
        _conditions = conditions;
    }

    public bool IsMet()
    {
        return _conditions.All(condition => condition.IsMet());
    }
}