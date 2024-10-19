using Fire_Emblem.TeamManagement;
using Fire_Emblem.TeamManagement.TeamValidation;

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

    public void ValidateTeamsWithRules(ValidationRules rules)
    {
        foreach (Team team in _teams)
        {
            rules.ValidateRules(team);
        }
    }
}