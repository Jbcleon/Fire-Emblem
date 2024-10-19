using Fire_Emblem.CombatManagement.RoundManagement;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.CombatManagement;

public class CombatBuilder
{

    public Combat Create(Team firstTeam, Team secondTeam)
    {
        RoundBuilder roundBuilder = new RoundBuilder();
        RoundHandler roundHandler = new RoundHandler(roundBuilder);
        CombatInitializer combatInitializer = new CombatInitializer(firstTeam, secondTeam);
        WinnerDeterminer winnerDeterminer = new WinnerDeterminer();

        return new Combat(firstTeam, secondTeam, combatInitializer, roundHandler, winnerDeterminer);
    }
}