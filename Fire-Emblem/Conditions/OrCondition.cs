namespace Fire_Emblem.Conditions
{
    public class OrCondition : ICondition
    {
        private readonly List<ICondition> _conditions;

        public OrCondition(List<ICondition> conditions)
        {
            _conditions = conditions.ToList();
        }

        public bool IsMet()
        {
            return _conditions.Any(condition => condition.IsMet());
        }
    }
}