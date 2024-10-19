namespace Fire_Emblem.TeamManagement.TeamValidation;

public class ValidationRules
{
    private readonly List<ITeamValidationRule> _validationRules = new List<ITeamValidationRule>();


    public void AddRule(ITeamValidationRule validationRule)
    {
        _validationRules.Add(validationRule);
    }

    public void ValidateRules(Team team)
    {
        foreach (ITeamValidationRule rule in _validationRules)
        {
            rule.Validate(team);
        }
    }
}