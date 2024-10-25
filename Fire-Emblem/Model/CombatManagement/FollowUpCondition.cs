using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public class FollowUpCondition
{
    private readonly Unit _counteringUnit;
    private readonly Unit _startingUnit;

    public FollowUpCondition(Unit startingUnit, Unit counteringUnit)
    {
        _startingUnit = startingUnit;
        _counteringUnit = counteringUnit;
    }

    public bool CanStartingUnitFollowUp()
    {
        return _startingUnit.CombatStats.GetValue(StatType.Spd) >=
               _counteringUnit.CombatStats.GetValue(StatType.Spd) + 5;
    }

    public bool CanCounteringUnitFollowUp()
    {
        return _counteringUnit.CombatStats.GetValue(StatType.Spd) >=
               _startingUnit.CombatStats.GetValue(StatType.Spd) + 5;
    }
}