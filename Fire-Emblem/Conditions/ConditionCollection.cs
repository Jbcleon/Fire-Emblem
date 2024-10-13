namespace Fire_Emblem.Conditions;

public class ConditionCollection
{
    private List<ICondition> _conditions = new List<ICondition>();

    public void AddCondition(ICondition condition)
    {
        _conditions.Add(condition);
    }

    public bool EvaluateAllConditions()
    {
        return _conditions.All(condition => condition.Evaluate());
    }
}