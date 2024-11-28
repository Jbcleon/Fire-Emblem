using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;

namespace Fire_Emblem.Model.EffectLogsGenerators;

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

    protected void LogIfNonZero(double value, string message)
    {
        if (value != 0)
        {
            Unit.EffectLogsBeforeCombat.AddLog(message);
        }
    }
}