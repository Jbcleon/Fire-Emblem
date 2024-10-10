using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement;

public static class AttackProcessor
{
    public static void ExecuteAttack(Unit attackingUnit, Unit defensiveUnit, IEffectProcessor effectProcessor)
    {
        effectProcessor.Apply();

        int damage = DamageCalculator.GetDamageOfUnit(attackingUnit, defensiveUnit);
        RoundInfoView.ShowAttackDamage(damage, attackingUnit, defensiveUnit);

        UnitCombatStatsManager.HandleDamage(defensiveUnit, damage);

        effectProcessor.Revert();
    }
}