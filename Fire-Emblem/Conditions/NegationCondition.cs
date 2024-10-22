namespace Fire_Emblem.Conditions;

public class NegationCondition : ICondition
{
    private readonly ICondition _condition;

    public NegationCondition(ICondition condition)
    {
        _condition = condition;
    }

    public bool IsMet()
    {
        bool conditionEvaluation = _condition.IsMet();
        return !conditionEvaluation;
    }
}