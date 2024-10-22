using Fire_Emblem.CombatManagement.Processors;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundEffectManager
{
    private readonly IEffectProcessor _generalEffectProcessor;
    private readonly Units _units;

    public RoundEffectManager(Unit firstUnit, Unit secondUnit)
    {
        _units = new Units();
        _units.AddUnit(firstUnit);
        _units.AddUnit(secondUnit);
        _generalEffectProcessor = new GeneralEffectProcessor(firstUnit, secondUnit);
    }

    public void DisplayEffects()
    {
        _units.DisplayEffects();
    }

    public void ApplyEffects()
    {
        _generalEffectProcessor.Apply();
    }

    public void RevertEffects()
    {
        _generalEffectProcessor.Revert();
    }
}