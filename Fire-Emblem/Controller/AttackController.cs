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
        UnitCombatStatsManager.HandleHpChange(defensiveUnit, -finalDamage);
        _effectProcessor.Revert();
        attackingUnit.HasAttacked = true;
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
        if (ShouldHeal(attackingUnit))
        {
            int hpRecovered = CalculateHpRecovered(attackingUnit, finalDamage);
            if (hpRecovered > 0)
            {
                ApplyHealing(attackingUnit, hpRecovered);
                RoundInfoView.ShowRecoveredHp(attackingUnit, hpRecovered,
                    attackingUnit.CombatStats.GetValue(StatType.HP));
            }
        }
    }

    private bool ShouldHeal(Unit attackingUnit)
    {
        return attackingUnit.AppliedEffectInfo.PercentOfHealing > 0;
    }

    private int CalculateHpRecovered(Unit attackingUnit, int finalDamage)
    {
        return Convert.ToInt32(Math.Floor(attackingUnit.AppliedEffectInfo.PercentOfHealing * finalDamage));
    }

    private void ApplyHealing(Unit attackingUnit, int hpRecovered)
    {
        attackingUnit.CombatStats.AddAmountToValue(StatType.HP, hpRecovered);
        if (attackingUnit.CombatStats.GetValue(StatType.HP) > attackingUnit.BaseStats.GetValue(StatType.HP))
        {
            attackingUnit.CombatStats.SetValue(StatType.HP, attackingUnit.BaseStats.GetValue(StatType.HP));
        }
    }
}