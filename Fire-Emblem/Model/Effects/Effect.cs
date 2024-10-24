using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects;

public abstract class Effect
{
    private readonly Priority _priority;
    protected readonly EffectInfoManager EffectInfoManager;
    protected readonly Unit UnitToApply;

    protected Effect(Unit unitToApply, Priority priority)
    {
        UnitToApply = unitToApply;
        _priority = priority;
        EffectInfoManager = new EffectInfoManager(unitToApply.AppliedEffectInfo);
    }

    public abstract void Apply();

    public Priority GetPrority()
    {
        return _priority;
    }
}