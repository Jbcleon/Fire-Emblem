using Fire_Emblem.Enums;

namespace Fire_Emblem.TeamManagement;

public static class TeamValidator
{
    public static bool ValidateTeams(List<Team> teams)
    {
        foreach (Team team in teams)
        {
            if (InvalidTeamSize(team) || HasDuplicateUnits(team) || !ValidateSkills(team))
            {
                return false;
            }
        }

        return true;
    }


    private static bool InvalidTeamSize(Team team)
    {
        const int minSizeOfTeam = 1;
        const int maxSizeOfTeam = 3;
        return team.UnitsList.Count is < minSizeOfTeam or > maxSizeOfTeam;
    }

    private static bool HasDuplicateUnits(Team team)
    {
        HashSet<string> unitsNameSet = new HashSet<string>();
        List<Unit> unitsList = team.UnitsList;
        foreach (Unit unit in unitsList)
        {
            unitsNameSet.Add(unit.UnitInfo[UnitStringAtribute.Name]);
        }

        return unitsList.Count != unitsNameSet.Count;
    }

    private static bool ValidateSkills(Team team)
    {
        List<Unit> unitsList = team.UnitsList;
        foreach (Unit unit in unitsList)
        {
            int maxAmountOfSkills = 2;
            if (unit.SkillsNames.Count > maxAmountOfSkills || HasDuplicateSkills(unit.SkillsNames))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasDuplicateSkills(List<string> skillsOfUnit)
    {
        HashSet<string> skillsSet = new HashSet<string>(skillsOfUnit);
        return skillsSet.Count != skillsOfUnit.Count;
    }
}