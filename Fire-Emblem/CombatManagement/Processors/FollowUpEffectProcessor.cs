using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class FollowUpEffectProcessor : IAttackEffectProcessor
{
    private readonly List<Unit> _units;

    public FollowUpEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit>{firstUnit, secondUnit};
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

    public int GetAdjustedDamageByEffects(int damage)
    {
        throw new NotImplementedException();
    }
}