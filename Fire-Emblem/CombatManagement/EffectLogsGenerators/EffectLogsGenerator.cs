using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

public abstract class EffectLogsGenerator
{
    protected readonly AppliedEffectInfo EffectInfo;
    protected readonly Unit Unit;
    protected readonly string UnitName;

    protected EffectLogsGenerator(Unit unit)
    {
        Unit = unit;
        EffectInfo = Unit.AppliedEffectInfo;
        UnitName = unit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
    }

    public abstract void GenerateLogs();
}