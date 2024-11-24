using Fire_Emblem.Model.TeamManagement;

namespace Fire_Emblem.TeamManagement;

public class TeamsComposition
{
    private readonly Dictionary<int, TeamUnitSkillRoster>
        _teamsComposition = new Dictionary<int, TeamUnitSkillRoster>();

    public void AddTeamUnitSkillRoster(int playerId, TeamUnitSkillRoster teamUnitSkillRoster)
    {
        _teamsComposition[playerId] = teamUnitSkillRoster;
    }

    public void AddUnitSkillBundle(int playerId, UnitSkillBundle unitSkillBundle)
    {
        TeamUnitSkillRoster teamUnitSkillRoster = _teamsComposition[playerId];
        teamUnitSkillRoster.AddUnitSkillBundle(unitSkillBundle);
    }

    public TeamUnitSkillRoster GetTeamUnitSkillRoster(int teamId)
    {
        return _teamsComposition[teamId];
    }
}