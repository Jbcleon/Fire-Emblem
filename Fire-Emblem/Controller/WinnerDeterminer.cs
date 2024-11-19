using Fire_Emblem.TeamManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class WinnerDeterminer
{
    public void DeclareWinner(Team firstTeam, Team secondTeam)
    {
        Team winner = AreTeamAlive(firstTeam) ? firstTeam : secondTeam;
        TeamCombatView.ShowWinner(winner);
    }

    private bool AreTeamAlive(Team team)
    {
        return team.Units.AnyUnitAlive();
    }
}