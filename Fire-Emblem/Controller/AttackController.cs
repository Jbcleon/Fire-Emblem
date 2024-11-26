using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;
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
        int finalDamage = CalculateFinalDamage(attackingUnit, defensiveUnit);
        RoundInfoView.ShowAttackDamage(finalDamage, attackingUnit, defensiveUnit);
        HandleHealing(attackingUnit, finalDamage);
        UnitCombatStatsManager.HandleDamage(defensiveUnit, finalDamage);
        _effectProcessor.Revert();
    }

    private int CalculateFinalDamage(Unit attackingUnit, Unit defensiveUnit)
    {
        DamageCalculator damageCalculator = new DamageCalculator(attackingUnit, defensiveUnit);
        int damage = damageCalculator.GetDamageOfUnit();
        return GetValidDamage(_effectProcessor.GetAdjustedDamageByEffects(attackingUnit, defensiveUnit, damage));
    }

    private int GetValidDamage(int damage)
    {
        return damage < 0 ? 0 : damage;
    }

    private void HandleHealing(Unit attackingUnit, int finalDamage)
    {
        if (attackingUnit.AppliedEffectInfo.PercentOfHealing > 0)
        {
            int hpRecovered = Convert.ToInt32(Math.Round(attackingUnit.AppliedEffectInfo.PercentOfHealing *
                                                         finalDamage));
            attackingUnit.CombatStats.AddAmountToValue(StatType.HP, hpRecovered);
            if (attackingUnit.CombatStats.GetValue(StatType.HP) > attackingUnit.BaseStats.GetValue(StatType.HP))
            {
                attackingUnit.CombatStats.SetValue(StatType.HP, attackingUnit.BaseStats.GetValue(StatType.HP));
            }
            RoundInfoView.ShowRecoveredHp(attackingUnit, hpRecovered, attackingUnit.CombatStats.GetValue(
                StatType.HP));
        }
    }



}