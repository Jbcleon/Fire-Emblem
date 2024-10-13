using Fire_Emblem.TeamManagement;

namespace Fire_Emblem;

public class Teams
{
    private List<Team> _teams = new List<Team>();

    public void AddTeam(Team team)
    {
        _teams.Add(team);
    }

    public Team GetTeamByIndex(int teamIndex)
    {
        return _teams[teamIndex];
    }

    public IReadOnlyList<Team> GetTeams()
    {
        return _teams.AsReadOnly();
    }
}