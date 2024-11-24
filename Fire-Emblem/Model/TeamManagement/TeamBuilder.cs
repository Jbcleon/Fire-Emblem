using Fire_Emblem.Model.TeamManagement;

namespace Fire_Emblem.TeamManagement;

public static class TeamBuilder
{
    public static Team CreateTeamFrom(TeamUnitSkillRoster teamUnitSkillRoster, int teamId)
    {
        Units unitsList = teamUnitSkillRoster.CreateUnits(teamId);
        Team team = new Team(unitsList, teamId);
        return team;
    }
}