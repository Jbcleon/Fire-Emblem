using Fire_Emblem_View;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Views;

public static class RoundInfoView
{
    private static View _view;

    public static void AssignView(View view)
    {
        _view = view;
    }

    public static void ShowStartOfRound(int numberOfRound, Unit startingUnit)
    {
        _view.WriteLine(
            $"Round {numberOfRound}: {startingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} " +
            $"(Player {startingUnit.TeamId}) comienza");
    }

    public static void ShowReaminingHpOfUnits(Unit startingUnit, Unit counteringUnit)
    {
        _view.WriteLine(
            $"{startingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} " +
            $"({startingUnit.CombatStats.GetValue(StatType.HP)}) : " +
            $"{counteringUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} " +
            $"({counteringUnit.CombatStats.GetValue(StatType.HP)})");
    }

    public static void ShowNoFollowUpMessage()
    {
        _view.WriteLine("Ninguna unidad puede hacer un follow up");
    }

    public static void ShowAttackDamage(int damage, Unit attackingUnit, Unit defensiveUnit)
    {
        _view.WriteLine(
            $"{attackingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} ataca a " +
            $"{defensiveUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} con {damage} de daño");
    }


    public static void ShowRecoveredHp(Unit attackingUnit, int recoveredHp, int remainingHp)
    {
        _view.WriteLine(
            $"{attackingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} recupera {recoveredHp} HP luego de atacar y queda con {remainingHp} HP.");
    }

    public static void ShowDamageBeforeCombat(Unit unit, int damage)
    {
        _view.WriteLine(
            $"{unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} recibe {damage} de daño antes de iniciar el combate y queda con {unit.CombatStats.GetValue(StatType.HP)} HP");
    }

    public static void ShowUpdateInHp(Unit unit, int hpChange)
    {
        _view.WriteLine(hpChange < 0
            ? $"{unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} recibe {-hpChange} de daño despues del combate"
            : $"{unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} recupera {hpChange} HP despues del combate");
    }

    public static void ShowAdvantageMessage(string message)
    {
        _view.WriteLine(message);
    }

    public static void ShowDeniedCounterAttack(Unit unit)
    {
        _view.WriteLine($"{unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} no podrá contraatacar");
    }

    public static void ShowNoFollowUpByUnit(Unit unit)
    {
        _view.WriteLine($"{unit.UnitInfo.GetAttribute(UnitStringAtribute.Name)} no puede hacer un follow up");
    }

    public static void ShowMessage(string message)
    {
        _view.WriteLine(message);
    }
}