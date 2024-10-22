using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage.ExtraDamage;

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