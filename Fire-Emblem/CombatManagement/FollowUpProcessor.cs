using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public class FollowUpProcessor
{
    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;
    private readonly FollowUpCondition _followUpCondition;

    public FollowUpProcessor(Unit startingUnit, Unit counteringUnit)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _followUpCondition = new FollowUpCondition(_startingUnit, _counteringUnit);
    }

    public void ExecuteFollowUp()
    {
        IAttackEffectProcessor followUp = new FollowUpEffectProcessor(_startingUnit, _counteringUnit);
        AttackProcessor attackProcessor = new AttackProcessor(followUp);

        if (_followUpCondition.CanStartingUnitFollowUp())
        {
            attackProcessor.ExecuteAttack(_startingUnit, _counteringUnit);
        }
        else if (_followUpCondition.CanCounteringUnitFollowUp())
        {
            attackProcessor.ExecuteAttack(_counteringUnit, _startingUnit);
        }
        else
        {
            RoundInfoView.ShowNoFollowUpMessage();
        }
    }
}