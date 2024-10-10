namespace Fire_Emblem.Conditions;

public class OrCondition : ICondition
{
    private readonly ICondition _firstCondition;
    private readonly ICondition _secondCondition;

    public OrCondition(ICondition firstCondition, ICondition secondCondition)
    {
        _firstCondition = firstCondition;
        _secondCondition = secondCondition;
    }

    public bool Evaluate()
    {
        return _firstCondition.Evaluate() || _secondCondition.Evaluate();
    }
}