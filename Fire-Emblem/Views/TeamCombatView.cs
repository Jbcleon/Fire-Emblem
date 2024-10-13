using Fire_Emblem_View;
using Fire_Emblem.Enums;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Views;

public static class TeamCombatView
{
    private static View _view;

    public static void AssignView(View view)
    {
        TeamCombatView._view = view;
    }

    public static int GetSelectedUnitForRound(Team team)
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

        int selectedUnit = Convert.ToInt32(_view.ReadLine());
        return selectedUnit;
    }

    public static void ShowWinner(Team team)
    {
        _view.WriteLine($"Player {team.PlayerId} ganó");
    }
}