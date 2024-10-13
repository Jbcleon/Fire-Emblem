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
        CombatUnits combatUnits = GetCombatUnits();
        _combatInitializer.ApplyBaseStatSkills(combatUnits);
        _combatInitializer.InitializeCombatStats(combatUnits);
        _roundHandler.ExecuteRounds(_firstTeam, _secondTeam);
        _winnerDeterminer.DeclareWinner(_firstTeam, _secondTeam);
    }

    private CombatUnits GetCombatUnits()
    {
        CombatUnits combatUnits = new CombatUnits();
        combatUnits.AddUnits(_firstTeam.Units.GetUnits());
        combatUnits.AddUnits(_secondTeam.Units.GetUnits());
        return combatUnits;
    }
}
