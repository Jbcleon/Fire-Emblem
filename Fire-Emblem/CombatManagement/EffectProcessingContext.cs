using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public class EffectProcessingContext
{
    public readonly Unit Unit;
    public readonly AppliedEffectInfo EffectInfo;
    public readonly string UnitName;

    public EffectProcessingContext(Unit unit)
    {
        Unit = unit;
        EffectInfo = unit.AppliedEffectInfo;
        UnitName = unit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
    }
}

