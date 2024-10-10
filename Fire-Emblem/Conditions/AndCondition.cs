namespace Fire_Emblem.Conditions;

public class AndCondition : ICondition
{
    private readonly List<ICondition> _conditions;

    public AndCondition(List<ICondition> conditions)
    {
        _conditions = conditions;
    }

    public bool Evaluate()
    {
        return _conditions.All(condition => condition.Evaluate());
    }
}