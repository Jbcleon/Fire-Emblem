using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class GeneralEffectProcessor : IEffectProcessor
{
    private readonly List<Unit> _units;

    public GeneralEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
    }


    public void Apply()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.Bonus.GetKeys())
            {
                unit.CombatStats.AddAmountToValue(stat, effectInfo.Bonus.GetValue(stat));
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.Penalty.GetValue(stat));
            }
        }
    }

    public void Revert()
    {
        foreach (Unit unit in _units)
        {
            AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
            foreach (StatType stat in effectInfo.Bonus.GetKeys())
            {
                unit.CombatStats.SubtractAmountToValue(stat, effectInfo.Bonus.GetValue(stat));
                unit.CombatStats.AddAmountToValue(stat, effectInfo.Penalty.GetValue(stat));
            }
        }
    }
}