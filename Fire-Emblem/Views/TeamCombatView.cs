using Fire_Emblem_View;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Views;

public static class TeamCombatView
{
    private static View _view;

    public static void AssignView(View view)
    {
        _view = view;
    }

    public static void ShowWinner(Team team)
    {
        _view.WriteLine($"Player {team.PlayerId} ganó");
    }

    public static int GetSelectedUnitForRound(Team team)
    {
        DisplayUnitOptions(team);
        return ReadSelectedUnit();
    }

    private static void DisplayUnitOptions(Team team)
    {
        _view.WriteLine($"Player {team.PlayerId} selecciona una opción");
        for (int i = 0; i < team.Units.GetCount(); i++)
        {
            Unit unit = team.Units.GetUnit(i);
            if (unit.CombatStats.GetValue(StatType.HP) > 0)
            {
                _view.WriteLine($"{i}: {unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)}");
            }
        }
    }

    private static int ReadSelectedUnit()
    {
        int selectedUnit = Convert.ToInt32(_view.ReadLine());
        return selectedUnit;
    }
}