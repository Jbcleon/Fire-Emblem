using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.CombatManagement;

public class FollowUpCondition
{
    private readonly Unit _counteringUnit;
    private readonly Unit _startingUnit;
    private const int FollowUpSpeedRequirement = 5;

    public FollowUpCondition(Unit startingUnit, Unit counteringUnit)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
    }

    public bool CanStartingUnitFollowUp()
    {
        return _startingUnit.CombatStats.GetValue(StatType.Spd) >=
               _counteringUnit.CombatStats.GetValue(StatType.Spd) + FollowUpSpeedRequirement;
    }

    public bool CanCounteringUnitFollowUp()
    {
        return _counteringUnit.CombatStats.GetValue(StatType.Spd) >=
               _startingUnit.CombatStats.GetValue(StatType.Spd) + FollowUpSpeedRequirement;
    }
}