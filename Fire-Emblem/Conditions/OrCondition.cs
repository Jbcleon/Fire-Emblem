namespace Fire_Emblem.Conditions
{
    public class OrCondition : ICondition
    {
        private readonly List<ICondition> _conditions;

        public OrCondition(IEnumerable<ICondition> conditions)
        {
            _conditions = conditions.ToList();
        }

        public bool Evaluate()
        {
            return _conditions.Any(condition => condition.Evaluate());
        }
    }
}