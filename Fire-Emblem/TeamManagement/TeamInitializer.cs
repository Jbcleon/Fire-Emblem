namespace Fire_Emblem.TeamManagement;

public class TeamInitializer
{
    private readonly string[] _teamsPaths;

    public TeamInitializer(string teamsFolder)
    {
        _teamsPaths = FilePathsOrganizer.GetSortedTeamsFilesPaths(teamsFolder);
    }

    public List<Team> InitializeTeams(int selectedFile)
    {
        const int firstTeamId = 1;
        const int secondTeamId = 2;

        string[] teamsInfo = TeamInfoReader.GetTeamsInfo(_teamsPaths, selectedFile);
        TeamsCompositionBuilder teamsCompositionBuilder = new TeamsCompositionBuilder(teamsInfo);

        TeamsComposition compositionOfTeams = teamsCompositionBuilder.GetCompositionTeamFrom();

        Team firstTeam = TeamBuilder.CreateTeamFrom(compositionOfTeams.GetTeamUnitSkillRoster(firstTeamId), firstTeamId);
        Team secondTeam = TeamBuilder.CreateTeamFrom(compositionOfTeams.GetTeamUnitSkillRoster(secondTeamId), secondTeamId);

        return new List<Team> { firstTeam, secondTeam };
    }

    public string[] GetTeamPaths() => _teamsPaths;
}
