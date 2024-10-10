using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class FirstAttackEffectProcessor : IEffectProcessor
{
    private readonly List<Unit> _units;

    public FirstAttackEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit>{firstUnit, secondUnit};
    }
    public void Apply()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.FirstAttackBonus.Keys)
            {
                unit.CombatStats[stat] += effectInfo.FirstAttackBonus[stat];
                unit.CombatStats[stat] -= effectInfo.FirstAttackPenalty[stat];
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
                unit.CombatStats[stat] -= effectInfo.FirstAttackBonus[stat];
                unit.CombatStats[stat] += effectInfo.FirstAttackPenalty[stat];
            }
        }
    }
}