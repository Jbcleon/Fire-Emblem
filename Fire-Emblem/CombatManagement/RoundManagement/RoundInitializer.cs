using Fire_Emblem.CombatManagement.Advantage;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundInitializer
{
    private readonly Unit _startingUnit;
    private readonly Unit _counteringUnit;
    private readonly int _roundNumber;
    private readonly AdvantageManager _advantageManager;

    public RoundInitializer(Unit firstUnit, Unit secondUnit, int roundNumber, AdvantageManager advantageManager)
    {
        _startingUnit = firstUnit;
        _counteringUnit = secondUnit;
        _roundNumber = roundNumber;
        _advantageManager = advantageManager;
    }

    public void Initialize()
    {
        InitializeEffectLogs();
        InitializeAppliedEffectInfo();
        AssignRivals();
        SetStartingUnit();
        RoundInfoView.ShowStartOfRound(_roundNumber, _startingUnit);
        _advantageManager.HandleAdvantage();
    }

    private void InitializeEffectLogs()
    {
        _startingUnit.EffectLogs = new EffectLogs();
        _counteringUnit.EffectLogs = new EffectLogs();
    }
    private void InitializeAppliedEffectInfo()
    {
        _startingUnit.AppliedEffectInfo = new AppliedEffectInfo();
        _counteringUnit.AppliedEffectInfo = new AppliedEffectInfo();
    }

    public void InitializeWeaponAdvantage()
    {
        _startingUnit.WeaponAdvantage = false;
        _counteringUnit.WeaponAdvantage = false;
    }

    private void AssignRivals()
    {
        _startingUnit.ActualRival = _counteringUnit;
        _counteringUnit.ActualRival = _startingUnit;
    }

    private void SetStartingUnit()
    {
        _startingUnit.IsStarterUnit = true;
        _counteringUnit.IsStarterUnit = false;
    }
}