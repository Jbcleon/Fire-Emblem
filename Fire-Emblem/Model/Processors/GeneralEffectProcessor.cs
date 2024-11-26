using Fire_Emblem.EffectInfo;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Processors;

namespace Fire_Emblem.Model.Processors;

public class GeneralEffectProcessor : IEffectProcessor
{
    private readonly Unit[] _units;

    public GeneralEffectProcessor(Unit firstUnit, Unit secondUnit)
    {
        _units = new Unit[] { firstUnit, secondUnit };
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