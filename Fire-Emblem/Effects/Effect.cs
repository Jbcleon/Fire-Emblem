using Fire_Emblem.CombatManagement.EffectInfo;

namespace Fire_Emblem.Effects;

public abstract class Effect
{
    protected readonly Unit UnitToApply;
    protected EffectInfoManager EffectInfoManager;

    protected Effect(Unit unitToApply)
    {
        UnitToApply = unitToApply;
        EffectInfoManager = new EffectInfoManager(unitToApply.AppliedEffectInfo);
    }

    public abstract void Apply();
}