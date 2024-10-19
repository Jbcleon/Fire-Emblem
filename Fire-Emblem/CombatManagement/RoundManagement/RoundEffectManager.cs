using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundEffectManager
{
    private readonly Units _units;
    private readonly IEffectProcessor _generalEffectProcessor;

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