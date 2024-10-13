using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public  class AttackProcessor
{
    private IEffectProcessor _effectProcessor;

    public AttackProcessor(IEffectProcessor effectProcessor)
    {
        _effectProcessor = effectProcessor;
    }


    public  void ExecuteAttack(Unit attackingUnit, Unit defensiveUnit)
    {
        _effectProcessor.Apply();

        int damage = DamageCalculator.GetDamageOfUnit(attackingUnit, defensiveUnit);
        RoundInfoView.ShowAttackDamage(damage, attackingUnit, defensiveUnit);

        UnitCombatStatsManager.HandleDamage(defensiveUnit, damage);

        _effectProcessor.Revert();
    }
}