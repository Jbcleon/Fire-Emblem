using Fire_Emblem.EffectInfo;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.EffectLogsGenerators;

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