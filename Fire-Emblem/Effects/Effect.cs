using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects;

public abstract class Effect
{
    protected readonly Unit UnitToApply;
    protected readonly EffectInfoManager EffectInfoManager;
    protected readonly Priority Priority;

    protected Effect(Unit unitToApply, Priority priority)
    {
        UnitToApply = unitToApply;
        Priority = priority;
        EffectInfoManager = new EffectInfoManager(unitToApply.AppliedEffectInfo);
    }

    public abstract void Apply();
}