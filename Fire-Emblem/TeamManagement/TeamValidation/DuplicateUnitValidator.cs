using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;

namespace Fire_Emblem.TeamManagement.TeamValidation;

public class DuplicateUnitValidator : ITeamValidationRule
{
    public void Validate(Team team)
    {
        HashSet<string> unitsNameSet = new HashSet<string>();
        Units unitsList = team.Units;
        foreach (Unit unit in unitsList.GetUnits())
        {
            unitsNameSet.Add(unit.UnitInfo.GetAttribute(UnitStringAtribute.Name));
        }

        if (unitsList.GetCount() != unitsNameSet.Count)
        {
            throw new InvalidTeamException();
        }
    }
}