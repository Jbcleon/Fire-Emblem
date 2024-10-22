namespace Fire_Emblem.Effects.Damage.AbsoluteDamageReduction;

public class AbsoluteDamageReductionEffect : Effect
{
    private readonly int _value;

    public AbsoluteDamageReductionEffect(Unit unitToApply, int value) : base(unitToApply)
    {
        _value = value;
    }

    public override void Apply()
    {
        EffectInfoManager.AddAbsoluteDamageReduction(_value);
    }
}