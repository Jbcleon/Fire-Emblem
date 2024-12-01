using Fire_Emblem.Model;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class Round
{
    private readonly Unit _counteringUnit;
    private readonly DamageBeforeCombatController _damageBeforeCombatController;
    private readonly HpAfterCombatController _hpAfterCombatController;
    private readonly RoundEffectController _roundEffectController;
    private readonly RoundExecutor _roundExecutor;
    private readonly RoundInitializer _roundInitializer;
    private readonly Unit _startingUnit;

    public Round(Unit startingUnit, Unit counteringUnit, RoundInitializer roundInitializer,
        RoundExecutor roundExecutor, RoundEffectController roundEffectController,
        DamageBeforeCombatController damageBeforeCombatController)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _roundInitializer = roundInitializer;
        _roundExecutor = roundExecutor;
        _roundEffectController = roundEffectController;
        _damageBeforeCombatController = damageBeforeCombatController;
        _hpAfterCombatController = new HpAfterCombatController(startingUnit, counteringUnit);
    }

    public void ExecuteRound()
    {
        _roundInitializer.Initialize();
        _roundEffectController.HandleEffectsBeforeCombat();
        _roundEffectController.DisplayEffectsBeforeCombat();
        _damageBeforeCombatController.HandleDamageBeforeCombat();
        _roundExecutor.Execute();
        _roundEffectController.HandleEffectsAfterCombat();
        _hpAfterCombatController.UpdateHpAfterCombat();
        SetLastRivals();
        _roundEffectController.RevertEffects();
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