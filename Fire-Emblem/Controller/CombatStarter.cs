using Fire_Emblem.CombatManagement;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Controller;

public class CombatStarter
{
    private readonly CombatBuilder _combatBuilder;

    public CombatStarter(CombatBuilder combatBuilder)
    {
        _combatBuilder = combatBuilder;
    }

    public void StartCombat(Team firstTeam, Team secondTeam)
    {
        Combat combat = _combatBuilder.Create(firstTeam, secondTeam);
        combat.ExecuteCombat();
    }
}