using Fire_Emblem_View;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Views;

public static class RoundInfoView
{
    private static View _view;

    public static void AssignView(View view)
    {
        RoundInfoView._view = view;
    }

    public static void ShowStartOfRound(int numberOfRound, Unit startingUnit)
    {
        _view.WriteLine(
            $"Round {numberOfRound}: {startingUnit.UnitInfo[UnitStringAtribute.Name]} (Player {startingUnit.TeamId}) comienza");
    }

    public static void ShowReaminingHpOfUnits(Unit startingUnit, Unit counteringUnit)
    {
        _view.WriteLine(
            $"{startingUnit.UnitInfo[UnitStringAtribute.Name]} ({startingUnit.CombatStats[StatType.HP]}) : {counteringUnit.UnitInfo[UnitStringAtribute.Name]} ({counteringUnit.CombatStats[StatType.HP]})");
    }

    public static void ShowNoFollowUpMessage()
    {
        _view.WriteLine("Ninguna unidad puede hacer un follow up");
    }

    public static void ShowAttackDamage(int damage, Unit attackingUnit, Unit defensiveUnit)
    {
        _view.WriteLine(
            $"{attackingUnit.UnitInfo[UnitStringAtribute.Name]} ataca a {defensiveUnit.UnitInfo[UnitStringAtribute.Name]} con {damage} de daño");
    }

    public static void ShowAdvantageMessage(string message)
    {
        _view.WriteLine(message);
    }
}