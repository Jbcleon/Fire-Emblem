using Fire_Emblem.Exceptions;

namespace Fire_Emblem.TeamManagement.TeamValidation;

public class TeamSizeValidator : ITeamValidationRule
{
    public void Validate(Team team)
    {
        const int minSizeOfTeam = 1;
        const int maxSizeOfTeam = 3;

        int countUnit = team.Units.GetCount();
        if (countUnit < minSizeOfTeam || countUnit > maxSizeOfTeam)
        {
            throw new InvalidTeamException();
        }
    }
}