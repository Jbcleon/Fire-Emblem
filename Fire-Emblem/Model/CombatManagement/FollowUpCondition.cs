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
        return CanUnitFollowUp(_startingUnit, _counteringUnit);
    }

    public bool CanCounteringUnitFollowUp()
    {
        return CanUnitFollowUp(_counteringUnit, _startingUnit);
    }

    private bool CanUnitFollowUp(Unit unit, Unit opponent)
    {
        if (!IsUnitAlive(unit))
        {
            return false;
        }

        int countFollowUp = 0;
        if (unit.CombatStats.GetValue(StatType.Spd) >=
            opponent.CombatStats.GetValue(StatType.Spd) + FollowUpSpeedRequirement)
        {
            countFollowUp++;
        }

        int guaranteedFollowUpCount = unit.AppliedEffectInfo.GuaranteedFollowUpCount;
        int negationFollowUpCount = unit.AppliedEffectInfo.NegationFollowUpCount;

        if (unit.AppliedEffectInfo.NeutralizeGuaranteedFollowUp)
        {
            guaranteedFollowUpCount = 0;
        }

        if (unit.AppliedEffectInfo.NeutralizeNegationFollowUp)
        {
            negationFollowUpCount = 0;
        }

        countFollowUp += guaranteedFollowUpCount;
        countFollowUp -= negationFollowUpCount;

        return countFollowUp > 0;
    }

    private bool IsUnitAlive(Unit unit)
    {
        return unit.CombatStats.GetValue(StatType.HP) > 0;
    }
}