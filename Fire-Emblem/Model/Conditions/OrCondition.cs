namespace Fire_Emblem.Conditions
{
    public class OrCondition : ICondition
    {
        private readonly ICondition[] _conditions;

        public OrCondition(ICondition[] conditions)
        {
            _conditions = conditions;
        }

        public bool IsMet()
        {
            return _conditions.Any(condition => condition.IsMet());
        }
    }
}