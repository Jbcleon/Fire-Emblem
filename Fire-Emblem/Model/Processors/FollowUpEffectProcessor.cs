using Fire_Emblem.EffectInfo;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;

namespace Fire_Emblem.Model.Processors;

public class FollowUpEffectProcessor : IAttackEffectProcessor
{
    private readonly Unit[] _units;

    public FollowUpEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new Unit[] { firstUnit, secondUnit };
    }

    public void Apply()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.FollowUpBonus.GetKeys())
            {
                unit.CombatStats.AddAmountToValue(stat, effectInfo.FollowUpBonus.GetValue(stat));
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.FollowUpPenalty.GetValue(stat));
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
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.FollowUpBonus.GetValue(stat));
                unit.CombatStats.AddAmountToValue(stat, effectInfo.FollowUpPenalty.GetValue(stat));
            }
        }
    }

    public int GetAdjustedDamageByEffects(Unit attackingUnit, Unit counteringUnit, int damage)
    {
        damage = ApplyExtraDamage(attackingUnit, damage);
        double newDamage = CalculateDamageAfterReductions(damage, counteringUnit);
        return ApplyAbsoluteDamageReduction(newDamage, counteringUnit);
    }

    private int ApplyExtraDamage(Unit attackingUnit, int damage)
    {
        damage += attackingUnit.AppliedEffectInfo.ExtraDamageAllAttacks;
        damage += attackingUnit.AppliedEffectInfo.ExtraDamageFollowUp;
        return damage;
    }

    private double CalculateDamageAfterReductions(int damage, Unit counteringUnit)
    {
        double reductionAllAttacks =counteringUnit.AppliedEffectInfo.PercentDamageReductionAllAttacks.
            CalculateTotalPercentDamageReduction(counteringUnit.AppliedEffectInfo.ReductionOfDamageReductionPercent);
        double reductionFollowUp = counteringUnit.AppliedEffectInfo.PercentDamageReductionFollowUp.
            CalculateTotalPercentDamageReduction(counteringUnit.AppliedEffectInfo.ReductionOfDamageReductionPercent);
        double newDamage = damage * (1 - reductionAllAttacks) * (1 - reductionFollowUp);
        return Math.Round(newDamage, 9);
    }

    private int ApplyAbsoluteDamageReduction(double newDamage, Unit counteringUnit)
    {
        int finalDamage = Convert.ToInt32(Math.Floor(newDamage));
        finalDamage -= counteringUnit.AppliedEffectInfo.AbsoluteDamageReduction;
        return finalDamage;
    }
}