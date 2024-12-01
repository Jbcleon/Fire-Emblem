using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Processors;

namespace Fire_Emblem.Controller;

public class RoundExecutor
{
    private readonly Unit _counteringUnit;
    private readonly FollowUpController _followUpController;

    private readonly Unit _startingUnit;

    public RoundExecutor(Unit firstUnit, Unit secondUnit, FollowUpController followUpController)
    {
        _startingUnit = firstUnit;
        _counteringUnit = secondUnit;
        _followUpController = followUpController;
    }

    public void Execute()
    {
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(_startingUnit, _counteringUnit);
        AttackController attackController = new AttackController(firstAttack);

        attackController.ExecuteAttack(_startingUnit, _counteringUnit);
        if (IsUnitDefeated(_counteringUnit)) return;

        if (!_counteringUnit.AppliedEffectInfo.DeniedCounterAttack ||
            _counteringUnit.AppliedEffectInfo.NeutralizeDeniedCounterAttack)
        {
            attackController.ExecuteAttack(_counteringUnit, _startingUnit);
        }

        if (IsUnitDefeated(_startingUnit)) return;

        _followUpController.ExecuteFollowUp();
    }

    private bool IsUnitDefeated(Unit unit)
    {
        return unit.CombatStats.GetValue(StatType.HP) == 0;
    }
}