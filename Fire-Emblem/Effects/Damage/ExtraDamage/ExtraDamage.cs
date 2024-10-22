using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public abstract class ExtraDamage : Effect
{
    protected ExtraDamage(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }
}