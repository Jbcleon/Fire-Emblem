using Fire_Emblem.CombatManagement.Processors;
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
        int finalDamage = _effectProcessor.GetAdjustedDamageByEffects(attackingUnit, defensiveUnit, damage);
        finalDamage = GetValidDamage(finalDamage);
        RoundInfoView.ShowAttackDamage(finalDamage, attackingUnit, defensiveUnit);

        UnitCombatStatsManager.HandleDamage(defensiveUnit, finalDamage);

        _effectProcessor.Revert();
    }


    private int  GetValidDamage(int damage)
    {
        return damage < 0 ? 0 : damage;
    }
}