namespace Fire_Emblem.TeamManagement.TeamValidation;

public class TeamValidator
{
    private readonly ValidationRules _validationRules;
    private readonly Teams _teams;

    public TeamValidator(Teams teams)
    {
        _teams = teams;
        _validationRules = new ValidationRules();
        _validationRules.AddRule(new TeamSizeValidator());
        _validationRules.AddRule(new DuplicateUnitValidator());
        _validationRules.AddRule(new SkillsValidator());
    }

    public void ValidateTeams()
    {
        _teams.ValidateTeamsWithRules(_validationRules);
    }
}