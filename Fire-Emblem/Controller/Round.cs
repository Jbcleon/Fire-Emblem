using Fire_Emblem.Model;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class Round
{
    private readonly Unit _counteringUnit;
    private readonly RoundEffectController _roundEffectController;
    private readonly RoundExecutor _roundExecutor;
    private readonly RoundInitializer _roundInitializer;
    private readonly Unit _startingUnit;
    private readonly HpAfterCombatController _hpAfterCombatController;
    private readonly DamageBeforeCombatController _damageBeforeCombatController;
    private readonly CounterAttackController _counterattackController;

    public Round(Unit startingUnit, Unit counteringUnit, RoundInitializer roundInitializer,
        RoundExecutor roundExecutor, RoundEffectController roundEffectController, DamageBeforeCombatController damageBeforeCombatController)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
        _roundInitializer = roundInitializer;
        _roundExecutor = roundExecutor;
        _roundEffectController = roundEffectController;
        _damageBeforeCombatController = damageBeforeCombatController;
        _hpAfterCombatController = new HpAfterCombatController(startingUnit, counteringUnit);
        _counterattackController = new CounterAttackController(counteringUnit);
    }

    public void ExecuteRound()
    {
        _roundInitializer.Initialize();
        _roundEffectController.HandleEffects();
        _damageBeforeCombatController.HandleDamageBeforeCombat();
        _counterattackController.HandleCounterAttack();
        _roundExecutor.Execute();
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