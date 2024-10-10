using Fire_Emblem.CombatManagement;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem;

public class CombatController
{
    private readonly CombatBuilder _combatBuilder;

    public CombatController(CombatBuilder combatBuilder)
    {
        _combatBuilder = combatBuilder;
    }

    public void StartCombat(Team firstTeam, Team secondTeam)
    {
        Combat combat = _combatBuilder.Create(firstTeam, secondTeam);
        combat.ExecuteCombat();
    }
}
