using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public static class FollowUpProcessor
{
    public static void ExecuteFollowUp(Unit startingUnit, Unit counteringUnit)
    {
        IEffectProcessor followUp = new FollowUpEffectProcessor(startingUnit, counteringUnit);
        if (startingUnit.CombatStats[StatType.Spd] >= counteringUnit.CombatStats[StatType.Spd] + 5)
        {
            AttackProcessor.ExecuteAttack(startingUnit, counteringUnit, followUp);
        }
        else if (counteringUnit.CombatStats[StatType.Spd] >= startingUnit.CombatStats[StatType.Spd] + 5)
        {
            AttackProcessor.ExecuteAttack(counteringUnit, startingUnit, followUp);
        }
        else
        {
            RoundInfoView.ShowNoFollowUpMessage();
        }
    }
}