namespace Fire_Emblem.Conditions;

public class NegationCondition : ICondition
{
    private readonly ICondition _condition;

    public NegationCondition(ICondition condition)
    {
        _condition = condition;
    }

    public bool Evaluate()
    {
        bool conditionEvaluation = _condition.Evaluate();
        return !conditionEvaluation;
    }
}