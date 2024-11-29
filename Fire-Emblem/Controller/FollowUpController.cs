using Fire_Emblem.CombatManagement;
using Fire_Emblem.Model;
using Fire_Emblem.Model.CombatManagement;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Processors;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class FollowUpController
{
    private readonly Unit _counteringUnit;
    private readonly FollowUpCondition _followUpCondition;
    private readonly Unit _startingUnit;
    private int _amountOfFollowUp = 0;

    public FollowUpController(Unit startingUnit, Unit counteringUnit)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _followUpCondition = new FollowUpCondition(_startingUnit, _counteringUnit);
    }

    public void ExecuteFollowUp()
    {
        IAttackEffectProcessor followUp = new FollowUpEffectProcessor(_startingUnit, _counteringUnit);
        AttackController attackController = new AttackController(followUp);
        if (CanStartingUnitFollowUp())
        {
            attackController.ExecuteAttack(_startingUnit, _counteringUnit);
            _amountOfFollowUp++;
        }
        else if (IsCounterAttackDenied())
        {
            RoundInfoView.ShowNoFollowUpByUnit(_startingUnit);
            return;
        }

        if (CanCounteringUnitFollowUp())
        {
            attackController.ExecuteAttack(_counteringUnit, _startingUnit);
            _amountOfFollowUp++;
        }

        if (HasNoFollowUp())
        {
            RoundInfoView.ShowNoFollowUpMessage();
        }

    }

    private bool CanStartingUnitFollowUp()
    {
        return _followUpCondition.CanStartingUnitFollowUp();
    }

    private bool IsCounterAttackDenied()
    {
        return _counteringUnit.AppliedEffectInfo is { DeniedCounterAttack: true, NeutralizeDeniedCounterAttack: false };
    }

    private bool CanCounteringUnitFollowUp()
    {
        return _followUpCondition.CanCounteringUnitFollowUp() ;
    }

    private bool HasNoFollowUp()
    {
        return _amountOfFollowUp == 0;
    }

}