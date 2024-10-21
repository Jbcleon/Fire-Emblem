using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public  class AttackProcessor
{
    private readonly IAttackEffectProcessor _effectProcessor;

    public AttackProcessor(IAttackEffectProcessor effectProcessor)
    {
        _effectProcessor = effectProcessor;
    }


    public  void ExecuteAttack(Unit attackingUnit, Unit defensiveUnit)
    {
        _effectProcessor.Apply();
        DamageCalculator damageCalculator = new DamageCalculator(attackingUnit, defensiveUnit);
        int damage = damageCalculator.GetDamageOfUnit();
        int newDamage = damage + attackingUnit.AppliedEffectInfo.ExtraDamageAllAttacks;
        RoundInfoView.ShowAttackDamage(newDamage, attackingUnit, defensiveUnit);

        UnitCombatStatsManager.HandleDamage(defensiveUnit, damage);

        _effectProcessor.Revert();
    }
}