using Fire_Emblem.CombatManagement.RoundManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class Combat
{
    private readonly Team _firstTeam;
    private readonly Team _secondTeam;
    private readonly CombatInitializer _combatInitializer;
    private readonly RoundHandler _roundHandler;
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
        List<Unit> units = _firstTeam.UnitsList.Concat(_secondTeam.UnitsList).ToList();
        _combatInitializer.ApplyBaseStatSkills(units);
        _combatInitializer.InitializeCombatStats(units);
        _roundHandler.ExecuteRounds(_firstTeam, _secondTeam);
        _winnerDeterminer.DeclareWinner(_firstTeam, _secondTeam);
    }
}
