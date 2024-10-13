namespace Fire_Emblem.Effects;

public class EffectCollection
{
    private readonly List<Effect> _effects = new List<Effect>();

    public void AddEffect(Effect effect)
    {
        _effects.Add(effect);
    }

    public IReadOnlyList<Effect> GetEffects()
    {
        return _effects.AsReadOnly();
    }
}