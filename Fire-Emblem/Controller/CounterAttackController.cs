using Fire_Emblem.Model;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class CounterAttackController
{
    private readonly Unit _counteringUnit;

    public CounterAttackController(Unit counteringUnit)
    {
        _counteringUnit = counteringUnit;
    }

    public void HandleCounterAttack()
    {
        if (_counteringUnit.AppliedEffectInfo.DeniedCounterAttack)
        {
            RoundInfoView.ShowDeniedCounterAttack(_counteringUnit);
        }
    }
}