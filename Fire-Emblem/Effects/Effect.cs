namespace Fire_Emblem.Effects;

public abstract class Effect
{
    protected Unit UnitToApply;

    protected Effect(Unit unitToApply)
    {
        UnitToApply = unitToApply;
    }

    public abstract void Apply();
}