using Fire_Emblem.Enums;
using Fire_Emblem.GameData;

namespace Fire_Emblem;

public class UnitAttributes
{
    private readonly Dictionary<UnitStringAtribute, string> _unitAttributes;

    public UnitAttributes(CharacterDataDto unitInfo)
    {
        _unitAttributes = new Dictionary<UnitStringAtribute, string>
        {
            { UnitStringAtribute.Name, unitInfo.Name },
            { UnitStringAtribute.Weapon, unitInfo.Weapon },
            { UnitStringAtribute.Gender, unitInfo.Gender },
            { UnitStringAtribute.DeathQuote, unitInfo.DeathQuote }
        };
    }

    public string GetAttribute(UnitStringAtribute unitStringAtribute)
    {
        return _unitAttributes[unitStringAtribute];
    }
}