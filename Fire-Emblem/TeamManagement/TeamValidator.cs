using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;

namespace Fire_Emblem.TeamManagement;

public static class TeamValidator
{
    public static void ValidateTeams(Teams teams)
    {
        foreach (Team team in teams.GetTeams())
        {
            if (InvalidTeamSize(team) || HasDuplicateUnits(team) || !ValidateSkills(team))
            {
                throw new InvalidTeamException();
            }
        }
    }


    private static bool InvalidTeamSize(Team team)
    {
        const int minSizeOfTeam = 1;
        const int maxSizeOfTeam = 3;
        return team.Units.GetCount() is < minSizeOfTeam or > maxSizeOfTeam;
    }

    private static bool HasDuplicateUnits(Team team)
    {
        HashSet<string> unitsNameSet = new HashSet<string>();
        Units unitsList = team.Units;
        foreach (Unit unit in unitsList.GetUnits())
        {
            unitsNameSet.Add(unit.UnitInfo[UnitStringAtribute.Name]);
        }

        return unitsList.GetCount() != unitsNameSet.Count;
    }

    private static bool ValidateSkills(Team team)
    {
        Units unitsList = team.Units;
        foreach (Unit unit in unitsList.GetUnits())
        {
            int maxAmountOfSkills = 2;
            if (unit.SkillsNames.GetCount() > maxAmountOfSkills || HasDuplicateSkills(unit.SkillsNames))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasDuplicateSkills(Skills skillsOfUnit)
    {
        HashSet<string> skillsSet =new HashSet<string>(skillsOfUnit.GetSkills());
        return skillsSet.Count != skillsOfUnit.GetCount();
    }
}