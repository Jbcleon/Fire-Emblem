
namespace Fire_Emblem.TeamManagement.TeamValidation;

public class TeamValidator
{
    private Teams _teams;
    private readonly List<ITeamValidationRule> _validationRules;

    public TeamValidator(Teams teams)
    {
        _teams = teams;
        _validationRules = new List<ITeamValidationRule>
        {
            new TeamSizeValidator(),
            new DuplicateUnitValidator(),
            new SkillsValidator()
        };
    }

    public void ValidateTeams()
    {
        foreach (Team team in _teams.GetTeams())
        {
            foreach (ITeamValidationRule rule in _validationRules)
            {
                rule.Validate(team);
            }
        }
    }
}