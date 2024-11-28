using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class SpecificExtraDamageEffect : ExtraDamage
{
    private readonly int _damageExtra;

    public SpecificExtraDamageEffect(Unit unitToApply, int damageExtra, Priority priority) : base(unitToApply, priority)
    {
        _damageExtra = damageExtra;
    }

    public override void Apply()
    {
        EffectInfoManager.AddExtraDamage(_damageExtra);
    }
}