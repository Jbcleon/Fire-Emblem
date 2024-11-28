using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public abstract class ExtraDamage : Effect
{
    protected ExtraDamage(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }
}