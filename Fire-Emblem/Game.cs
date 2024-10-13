using Fire_Emblem_View;
using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.RoundManagement;
using Fire_Emblem.Exceptions;
using Fire_Emblem.GameData;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.TeamManagement.TeamValidation;
using Fire_Emblem.Views;


namespace Fire_Emblem;

public class Game
{
    private readonly TeamInitializer _teamInitializer;
    private readonly CombatController _combatController;

    public Game(View view, string teamsFolder)
    {
        _teamInitializer = new TeamInitializer(teamsFolder);
        ViewAssigner viewAssigner = new ViewAssigner();
        viewAssigner.Assign(view);
        _combatController = new CombatController(new CombatBuilder());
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

        _combatController.StartCombat(firstTeam, secondTeam);

    }
}
