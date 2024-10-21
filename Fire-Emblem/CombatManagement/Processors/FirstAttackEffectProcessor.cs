using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class FirstAttackEffectProcessor : IAttackEffectProcessor
{
    private readonly List<Unit> _units;

    public FirstAttackEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
    }

    public void Apply()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.FirstAttackBonus.GetKeys())
            {
                unit.CombatStats.AddAmountToValue(stat, effectInfo.FirstAttackBonus.GetValue(stat));
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.FirstAttackPenalty.GetValue(stat));
            }
        }
    }

    public void Revert()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.FirstAttackBonus.GetKeys())
            {
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.FirstAttackBonus.GetValue(stat));
                unit.CombatStats.AddAmountToValue(stat, effectInfo.FirstAttackPenalty.GetValue(stat));
            }
        }
    }

    public int GetAdjustedDamageByEffects(Unit attackingUnit, Unit counteringUnit, int damage)
    {
        damage += attackingUnit.AppliedEffectInfo.ExtraDamageAllAttacks;
        damage += attackingUnit.AppliedEffectInfo.ExtraDamageFirstAttack;
        double reductionAllAttacks = counteringUnit.AppliedEffectInfo.PercentDamageReductionAllAttacks;
        double reductionFirstAttack = counteringUnit.AppliedEffectInfo.PercentDamageReductionFirstAttack;
        double newDamage = damage * (1 - reductionAllAttacks) * (1 - reductionFirstAttack);
        newDamage = Math.Round(newDamage, 9);
        int finalDamage = Convert.ToInt32(Math.Floor(newDamage));
        finalDamage -= counteringUnit.AppliedEffectInfo.AbsoluteDamageReduction;
        finalDamage = GetValidDamage(finalDamage);
        return finalDamage;
    }

    private int  GetValidDamage(int damage)
    {
        return damage < 0 ? 0 : damage;
    }
}