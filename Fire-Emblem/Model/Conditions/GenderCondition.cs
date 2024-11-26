using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class GenderCondition : ICondition
{
    private readonly GenderType _gender;
    private readonly Unit _unit;

    public GenderCondition(Unit unit, GenderType gender)
    {
        _unit = unit;
        _gender = gender;
    }

    public bool IsMet()
    {
        GenderType genderOfUnit =
            (GenderType)Enum.Parse(typeof(GenderType), _unit.UnitInfo.GetAttribute(UnitStringAtribute.Gender));
        return genderOfUnit == _gender;
    }
}