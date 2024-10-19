using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;

namespace Fire_Emblem.TeamManagement.TeamValidation;

public class DuplicateUnitValidator : ITeamValidationRule
{
    public void Validate(Team team)
    {
        HashSet<string> unitsNameSet = team.Units.GetUnitsNameSet();

        if (team.Units.GetCount() != unitsNameSet.Count)
        {
            throw new InvalidTeamException();
        }
    }
}