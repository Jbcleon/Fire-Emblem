using Fire_Emblem.CombatManagement.EffectLogsGenerators;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class Round
{
    private readonly Unit _counteringUnit;
    private readonly RoundEffectManager _roundEffectManager;
    private readonly RoundExecutor _roundExecutor;
    private readonly RoundInitializer _roundInitializer;
    private readonly Unit _startingUnit;

    public Round(Unit startingUnit, Unit counteringUnit, RoundInitializer roundInitializer,
        RoundExecutor roundExecutor, RoundEffectManager roundEffectManager)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _roundInitializer = roundInitializer;
        _roundExecutor = roundExecutor;
        _roundEffectManager = roundEffectManager;
    }

    public void ExecuteRound()
    {
        _roundInitializer.Initialize();
        _roundEffectManager.HandleEffects();
        _roundExecutor.Execute();
        SetLastRivals();
        _roundEffectManager.RevertEffects();
        ShowRemainingHp();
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