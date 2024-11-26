using Fire_Emblem.CombatManagement;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Processors;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class AttackController
{
    private readonly IAttackEffectProcessor _effectProcessor;

    public AttackController(IAttackEffectProcessor effectProcessor)
    {
        _effectProcessor = effectProcessor;
    }


    public void ExecuteAttack(Unit attackingUnit, Unit defensiveUnit)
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


    private int GetValidDamage(int damage)
    {
        return damage < 0 ? 0 : damage;
    }
}