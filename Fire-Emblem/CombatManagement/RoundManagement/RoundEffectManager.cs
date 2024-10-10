using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundEffectManager
{
    private readonly List<Unit> _units;
    private readonly IEffectProcessor _generalEffectProcessor;

    public RoundEffectManager(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> { firstUnit, secondUnit };
        _generalEffectProcessor = new GeneralEffectProcessor(firstUnit, secondUnit);
    }

    public void DisplayEffects()
    {
        foreach (Unit unit in _units)
        {
            SkillsManagerView.ShowBonusAndPenalty(unit.AppliedEffectInfo, unit.UnitInfo[UnitStringAtribute.Name]);
            NeutralizerEffectProcessor.ProcessNeutralizedEffects(unit);
            SkillsManagerView.ShowNeutralizedEffects(unit);
        }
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