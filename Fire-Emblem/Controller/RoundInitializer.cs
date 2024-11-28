using Fire_Emblem.CombatManagement;
using Fire_Emblem.EffectInfo;
using Fire_Emblem.Model;
using Fire_Emblem.Model.CombatManagement;
using Fire_Emblem.Model.EffectInfo;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class RoundInitializer
{
    private readonly AdvantageController _advantageController;
    private readonly Unit _counteringUnit;
    private readonly int _roundNumber;
    private readonly Unit _startingUnit;

    public RoundInitializer(Unit firstUnit, Unit secondUnit, int roundNumber, AdvantageController advantageController)
    {
        _startingUnit = firstUnit;
        _counteringUnit = secondUnit;
        _roundNumber = roundNumber;
        _advantageController = advantageController;
    }

    public void Initialize()
    {
        InitializeEffectLogs();
        InitializeAppliedEffectInfo();
        InitializeWeaponAdvantage();
        InitializeBoolHasAttacked();
        IncreaseCombatCount();
        SetFirstCombatBoolsForUnits();
        AssignRivals();
        SetStartingUnit();
        SetInitialCombatStats();
        RoundInfoView.ShowStartOfRound(_roundNumber, _startingUnit);
        _advantageController.HandleAdvantage();
    }

    private void InitializeEffectLogs()
    {
        _startingUnit.EffectLogsBeforeCombat = new EffectLogs();
        _counteringUnit.EffectLogsBeforeCombat = new EffectLogs();
    }

    private void InitializeAppliedEffectInfo()
    {
        _startingUnit.AppliedEffectInfo = new AppliedEffectInfo();
        _counteringUnit.AppliedEffectInfo = new AppliedEffectInfo();
    }

    private void InitializeWeaponAdvantage()
    {
        _startingUnit.WeaponAdvantage = false;
        _counteringUnit.WeaponAdvantage = false;
    }

    private void InitializeBoolHasAttacked()
    {
        _startingUnit.HasAttacked = false;
        _counteringUnit.HasAttacked = false;
    }

    private void IncreaseCombatCount()
    {
        _startingUnit.CombatAsStartingCount += 1;
        _counteringUnit.CombatAsCounteringCount += 1;
    }

    private void SetFirstCombatBoolsForUnits()
    {
        _startingUnit.FirstCombatStarting = _startingUnit.CombatAsStartingCount == 1;

        _startingUnit.FirstCombatCountering = false;

        _counteringUnit.FirstCombatCountering = _counteringUnit.CombatAsCounteringCount == 1;
        _counteringUnit.FirstCombatStarting = false;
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

    private void SetInitialCombatStats()
    {
        _startingUnit.InitialCombatStats = _startingUnit.CombatStats.Clone();
        _counteringUnit.InitialCombatStats = _counteringUnit.CombatStats.Clone();
    }
}