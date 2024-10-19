
namespace Fire_Emblem.TeamManagement;

public static class TeamBuilder
{
    public static Team CreateTeamFrom(TeamUnitSkillRoster teamUnitSkillRoster, int teamId)
    {
        Units unitsList = new Units();
        teamUnitSkillRoster.CreateUnits(unitsList, teamId);
        Team team = new Team(unitsList, teamId);
        return team;
    }
}