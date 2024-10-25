using Fire_Emblem.CombatManagement;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Controller;

public class CombatManager
{
    private readonly CombatBuilder _combatBuilder;

    public CombatManager(CombatBuilder combatBuilder)
    {
        _combatBuilder = combatBuilder;
    }

    public void StartCombat(Team firstTeam, Team secondTeam)
    {
        Combat combat = _combatBuilder.Create(firstTeam, secondTeam);
        combat.ExecuteCombat();
    }
}