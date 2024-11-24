using Fire_Emblem.CombatManagement;
using Fire_Emblem.Model.CombatManagement;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Controller;

public class Combat
{
    private readonly CombatInitializer _combatInitializer;
    private readonly Team _firstTeam;
    private readonly RoundHandler _roundHandler;
    private readonly Team _secondTeam;
    private readonly WinnerDeterminer _winnerDeterminer;

    public Combat(Team firstTeam, Team secondTeam,
        CombatInitializer combatInitializer,
        RoundHandler roundHandler,
        WinnerDeterminer winnerDeterminer)
    {
        _firstTeam = firstTeam;
        _secondTeam = secondTeam;
        _combatInitializer = combatInitializer;
        _roundHandler = roundHandler;
        _winnerDeterminer = winnerDeterminer;
    }

    public void ExecuteCombat()
    {
        _combatInitializer.ApplyBaseStatSkillsTeams();
        _combatInitializer.InitializeTeamsCombatStats();
        _roundHandler.ExecuteRounds(_firstTeam, _secondTeam);
        _winnerDeterminer.DeclareWinner(_firstTeam, _secondTeam);
    }
}