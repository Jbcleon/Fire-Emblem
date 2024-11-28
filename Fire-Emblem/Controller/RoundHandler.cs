using Fire_Emblem.Model;
using Fire_Emblem.TeamManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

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
        while (AreTeamsAlive(firstTeam, secondTeam))
        {
            HandleRound(firstTeam, secondTeam);
        }
    }

    private void HandleRound(Team firstTeam, Team secondTeam)
    {
        (Team startingTeam, Team counteringTeam) = GetTeamsOrderForRound(firstTeam, secondTeam);
        RemoveDeadUnitsFromTeams(firstTeam, secondTeam);
        Unit startingUnit = GetSelectedUnit(startingTeam);
        Unit counteringUnit = GetSelectedUnit(counteringTeam);
        Round round = _roundBuilder.Create(_numberOfRounds, startingUnit, counteringUnit);
        round.ExecuteRound();
        _numberOfRounds++;
    }

    private (Team, Team) GetTeamsOrderForRound(Team firstTeam, Team secondTeam)
    {
        return _numberOfRounds % 2 == 1 ? (firstTeam, secondTeam) : (secondTeam, firstTeam);
    }

    private bool AreTeamsAlive(Team firstTeam, Team secondTeam)
    {
        return IsTeamAlive(firstTeam) && IsTeamAlive(secondTeam);
    }

    private bool IsTeamAlive(Team team)
    {
        return team.Units.AnyUnitAlive();
    }

    private void RemoveDeadUnitsFromTeams(Team firstTeam, Team secondTeam)
    {
        firstTeam.Units.RemoveUnitsWithZeroHp();
        secondTeam.Units.RemoveUnitsWithZeroHp();
    }

    private Unit GetSelectedUnit(Team team)
    {
        int chosenUnitIndex = TeamCombatView.GetSelectedUnitForRound(team);
        Unit chosenUnit = team.Units.GetUnit(chosenUnitIndex);
        chosenUnit.Allies = team.Units.GetAllies(chosenUnit);
        return  chosenUnit;
    }
}