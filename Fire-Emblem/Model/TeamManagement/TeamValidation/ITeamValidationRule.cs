namespace Fire_Emblem.TeamManagement.TeamValidation;

public interface ITeamValidationRule
{
    void Validate(Team team);
}