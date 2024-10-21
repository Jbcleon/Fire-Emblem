using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundExecutor
{

    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;
    private readonly FollowUpProcessor _followUpProcessor;

    public RoundExecutor(Unit firstUnit, Unit secondUnit, FollowUpProcessor followUpProcessor)
    {
        _startingUnit = firstUnit;
        _counteringUnit = secondUnit;
        _followUpProcessor = followUpProcessor;
    }

    public void Execute()
    {

        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(_startingUnit, _counteringUnit);
        AttackProcessor attackProcessor = new AttackProcessor(firstAttack);

        attackProcessor.ExecuteAttack(_startingUnit, _counteringUnit);
        if (IsUnitDefeated(_counteringUnit)) return;

        attackProcessor.ExecuteAttack(_counteringUnit, _startingUnit);
        if (IsUnitDefeated(_startingUnit)) return;


        _followUpProcessor.ExecuteFollowUp();
    }

    private bool IsUnitDefeated(Unit unit)
    {
        return unit.CombatStats.GetValue(StatType.HP) == 0;
    }
}