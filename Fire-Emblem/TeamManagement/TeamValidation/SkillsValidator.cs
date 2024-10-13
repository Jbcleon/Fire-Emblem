using Fire_Emblem.Exceptions;

namespace Fire_Emblem.TeamManagement.TeamValidation;

public class SkillsValidator: ITeamValidationRule
{
    public void Validate(Team team)
    {
        Units unitsList = team.Units;
        foreach (Unit unit in unitsList.GetUnits())
        {
            int maxAmountOfSkills = 2;
            if (unit.SkillsNames.GetCount() > maxAmountOfSkills || HasDuplicateSkills(unit.SkillsNames))
            {
                throw new InvalidTeamException();
            }
        }
    }

    private bool HasDuplicateSkills(Skills skillsOfUnit)
    {
        HashSet<string> skillsSet = new HashSet<string>(skillsOfUnit.GetSkills());
        return skillsSet.Count != skillsOfUnit.GetCount();
    }
}