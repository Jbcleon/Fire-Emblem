using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundExecutor
{

    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;

    public RoundExecutor(Unit firstUnit, Unit secondUnit)
    {
        _startingUnit = firstUnit;
        _counteringUnit = secondUnit;
    }

    public void Execute()
    {
        IEffectProcessor firstAttack = new FirstAttackEffectProcessor(_startingUnit, _counteringUnit);
        AttackProcessor.ExecuteAttack(_startingUnit, _counteringUnit, firstAttack);
        if (IsUnitDefeated(_counteringUnit)) return;

        AttackProcessor.ExecuteAttack(_counteringUnit, _startingUnit, firstAttack);
        if (IsUnitDefeated(_startingUnit)) return;

        FollowUpProcessor.ExecuteFollowUp(_startingUnit, _counteringUnit);
    }

    private bool IsUnitDefeated(Unit unit)
    {
        return unit.CombatStats[StatType.HP] == 0;
    }
}