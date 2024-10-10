using Fire_Emblem.CombatManagement.RoundManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class RoundHandler
{
    private readonly RoundBuilder _roundBuilder;
    private int _numberOfRounds = 1;

    public RoundHandler(RoundBuilder roundBuilder)
    {
        _roundBuilder = roundBuilder;
    }

    public void ExecuteRounds(Team firstTeam, Team secondTeam)
    {
        while (TeamsAreAlive(firstTeam, secondTeam))
        {
            HandleRound(firstTeam, secondTeam);
        }
    }

    private void HandleRound(Team firstTeam, Team secondTeam)
    {
        (Team startingTeam, Team counteringTeam) = GetTurnOfRound(firstTeam, secondTeam);
        RemoveDeadUnitsFromTeams(firstTeam, secondTeam);
        Unit startingUnit = GetSelectedUnit(startingTeam);
        Unit counteringUnit = GetSelectedUnit(counteringTeam);
        Round round = _roundBuilder.Create(_numberOfRounds, startingUnit, counteringUnit);
        round.ExecuteRound();
        _numberOfRounds++;
    }

    private (Team, Team) GetTurnOfRound(Team firstTeam, Team secondTeam)
    {
        return _numberOfRounds % 2 == 1 ? (firstTeam, secondTeam) : (secondTeam, firstTeam);
    }

    private bool TeamsAreAlive(Team firstTeam, Team secondTeam)
    {
        return AreAliveTeam(firstTeam) && AreAliveTeam(secondTeam);
    }

    private bool AreAliveTeam(Team team)
    {
        return team.UnitsList.Any(unit => unit.CombatStats[StatType.HP] > 0);
    }

    private void RemoveDeadUnitsFromTeams(Team firstTeam, Team secondTeam)
    {
        firstTeam.UnitsList.RemoveAll(unit => unit.CombatStats[StatType.HP] == 0);
        secondTeam.UnitsList.RemoveAll(unit => unit.CombatStats[StatType.HP] == 0);
    }

    private Unit GetSelectedUnit(Team team)
    {
        int chosenUnitIndex = TeamCombatView.GetSelectedUnitForRound(team);
        return team.UnitsList[chosenUnitIndex];
    }
}
