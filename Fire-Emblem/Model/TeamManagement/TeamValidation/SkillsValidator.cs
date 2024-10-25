namespace Fire_Emblem.TeamManagement.TeamValidation;

public class SkillsValidator : ITeamValidationRule
{
    public void Validate(Team team)
    {
        team.Units.ValidateSkills();
    }
}