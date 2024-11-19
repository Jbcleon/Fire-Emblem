using Fire_Emblem_View;
using Fire_Emblem.CombatManagement;
using Fire_Emblem.Exceptions;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.TeamManagement.TeamValidation;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class Game
{
    private readonly CombatStarter _combatStarter;
    private readonly TeamInitializer _teamInitializer;

    public Game(View view, string teamsFolder)
    {
        _teamInitializer = new TeamInitializer(teamsFolder);
        ViewAssigner viewAssigner = new ViewAssigner();
        viewAssigner.Assign(view);
        _combatStarter = new CombatStarter(new CombatBuilder());
    }

    public void Play()
    {
        int selectedFile = TeamSelectionView.GetSelectedFile(_teamInitializer.GetTeamPaths());
        Teams teams = _teamInitializer.InitializeTeams(selectedFile);
        try
        {
            TeamValidator teamValidator = new TeamValidator(teams);
            teamValidator.ValidateTeams();
        }
        catch (GameException error)
        {
            TeamSelectionView.ShowMessage(error.Message);
            return;
        }

        const int indexFirstTeam = 0;
        const int indexSecondTeam = 1;

        Team firstTeam = teams.GetTeamByIndex(indexFirstTeam);
        Team secondTeam = teams.GetTeamByIndex(indexSecondTeam);

        _combatStarter.StartCombat(firstTeam, secondTeam);
    }
}