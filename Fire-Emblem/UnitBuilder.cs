using Fire_Emblem.Enums;
using Fire_Emblem.GameData;

namespace Fire_Emblem;

public static class UnitBuilder
{
    public static Unit CreateUnit(CharacterDataDto unitInfo, Skills skillsNames, int teamId)
    {
        Stats stats = new Stats(unitInfo);
        UnitAttributes unitAttributes = new UnitAttributes(unitInfo);
        Unit unit = new Unit(skillsNames, teamId, stats, unitAttributes);

        return unit;
    }


}