using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class GenderCondition : ICondition
{
    private readonly Unit _unit;
    private readonly GenderType _gender;

    public GenderCondition(Unit unit, GenderType gender)
    {
        _unit = unit;
        _gender = gender;
    }

    public bool Evaluate()
    {
        GenderType genderOfUnit = (GenderType)Enum.Parse(typeof(GenderType), _unit.UnitInfo.GetAttribute(UnitStringAtribute.Gender));
        return genderOfUnit == _gender;
    }
}