using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class Round
{
    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;
    private readonly SkillApplier _skillApplier;
    private readonly RoundInitializer _roundInitializer;
    private readonly RoundExecutor _roundExecutor;
    private readonly RoundEffectManager _roundEffectManager;

    public Round(Unit startingUnit, Unit counteringUnit,
        SkillApplier skillApplier, RoundInitializer roundInitializer,
        RoundExecutor roundExecutor, RoundEffectManager roundEffectManager)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _skillApplier = skillApplier;
        _roundInitializer = roundInitializer;
        _roundExecutor = roundExecutor;
        _roundEffectManager = roundEffectManager;
    }

    public void ExecuteRound()
    {
        _roundInitializer.Initialize();
        HandleEffects();
        _roundExecutor.Execute();
        SetLastRivals();
        _roundEffectManager.RevertEffects();
        ShowRemainingHp();
    }

    private void  HandleEffects()
    {
        _skillApplier.ApplyPrimaryEffects();
        _roundEffectManager.ApplyEffects();
        _skillApplier.ApplyDamageEffects();
        _roundEffectManager.DisplayEffects();
    }
    private void SetLastRivals()
    {
        _startingUnit.LastRival = _counteringUnit;
        _counteringUnit.LastRival = _startingUnit;
    }

    private void ShowRemainingHp()
    {
        RoundInfoView.ShowReaminingHpOfUnits(_startingUnit, _counteringUnit);
    }
}