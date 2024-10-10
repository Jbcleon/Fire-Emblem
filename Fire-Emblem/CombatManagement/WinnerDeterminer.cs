using Fire_Emblem.Enums;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class WinnerDeterminer
{
    public void DeclareWinner(Team firstTeam, Team secondTeam)
    {
        Team winner = AreAliveTeam(firstTeam) ? firstTeam : secondTeam;
        TeamCombatView.ShowWinner(winner);
    }

    private bool AreAliveTeam(Team team)
    {
        return team.UnitsList.Any(unit => unit.CombatStats[StatType.HP] > 0);
    }
}
