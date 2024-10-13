using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class FollowUpProcessor
{

    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;


    public FollowUpProcessor(Unit startingUnit, Unit counteringUnit)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
    }

    public void ExecuteFollowUp()
    {
        IEffectProcessor followUp = new FollowUpEffectProcessor(_startingUnit, _counteringUnit);
        AttackProcessor attackProcessor = new AttackProcessor(followUp);

        if (_startingUnit.CombatStats.GetValue(StatType.Spd) >= _counteringUnit.CombatStats.GetValue(StatType.Spd) + 5)
        {
            attackProcessor.ExecuteAttack(_startingUnit, _counteringUnit);
        }
        else if (_counteringUnit.CombatStats.GetValue(StatType.Spd) >= _startingUnit.CombatStats.GetValue(StatType.Spd) + 5)
        {
            attackProcessor.ExecuteAttack(_counteringUnit, _startingUnit);
        }
        else
        {
            RoundInfoView.ShowNoFollowUpMessage();
        }
    }
}