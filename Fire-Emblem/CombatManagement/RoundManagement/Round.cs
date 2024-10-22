using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class Round
{
    private readonly Unit _counteringUnit;
    private readonly Appliers _damageEffects;
    private readonly Appliers _primaryEffects;
    private readonly RoundEffectManager _roundEffectManager;
    private readonly RoundExecutor _roundExecutor;
    private readonly RoundInitializer _roundInitializer;
    private readonly Unit _startingUnit;

    public Round(Unit startingUnit, Unit counteringUnit, Appliers primaryEffectsAppliers,
        Appliers damageEffectsAppliers, RoundInitializer roundInitializer,
        RoundExecutor roundExecutor, RoundEffectManager roundEffectManager)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _primaryEffects = primaryEffectsAppliers;
        _damageEffects = damageEffectsAppliers;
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

    private void HandleEffects()
    {
        _primaryEffects.Apply();
        _roundEffectManager.ApplyEffects();
        _damageEffects.Apply();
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