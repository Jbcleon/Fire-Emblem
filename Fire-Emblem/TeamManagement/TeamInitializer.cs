namespace Fire_Emblem.TeamManagement;

public class TeamInitializer
{
    private readonly TeamInfoReader _teamInfoReader;
    private readonly string[] _teamsPaths;

    public TeamInitializer(string teamsFolder)
    {
        FilePathsOrganizer filePathsOrganizer = new FilePathsOrganizer(teamsFolder);
        _teamsPaths = filePathsOrganizer.GetSortedTeamsFilesPaths();
        _teamInfoReader = new TeamInfoReader(_teamsPaths);
    }

    public Teams InitializeTeams(int selectedFile)
    {
        const int firstTeamId = 1;
        const int secondTeamId = 2;

        string[] teamsInfo = _teamInfoReader.GetTeamsInfo(selectedFile);
        TeamsCompositionBuilder teamsCompositionBuilder = new TeamsCompositionBuilder(teamsInfo);

        TeamsComposition compositionOfTeams = teamsCompositionBuilder.GetCompositionTeamFrom();

        Team firstTeam =
            TeamBuilder.CreateTeamFrom(compositionOfTeams.GetTeamUnitSkillRoster(firstTeamId), firstTeamId);
        Team secondTeam =
            TeamBuilder.CreateTeamFrom(compositionOfTeams.GetTeamUnitSkillRoster(secondTeamId), secondTeamId);

        Teams teams = new Teams();
        teams.AddTeam(firstTeam);
        teams.AddTeam(secondTeam);

        return teams;
    }

    public string[] GetTeamPaths() => _teamsPaths;
}