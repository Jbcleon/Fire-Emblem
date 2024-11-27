using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

public abstract class ExtraDamage : Effect
{
    protected ExtraDamage(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }
}