using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class FollowUpEffectProcessor : IEffectProcessor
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
            foreach (StatType stat in effectInfo.FollowUpBonus.Keys)
            {
                unit.CombatStats[stat] += effectInfo.FollowUpBonus[stat];
                unit.CombatStats[stat] -= effectInfo.FollowUpPenalty[stat];
            }
        }
    }

    public void Revert()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.FirstAttackBonus.Keys)
            {
                unit.CombatStats[stat] -= effectInfo.FollowUpBonus[stat];
                unit.CombatStats[stat] += effectInfo.FollowUpPenalty[stat];
            }
        }
    }
}