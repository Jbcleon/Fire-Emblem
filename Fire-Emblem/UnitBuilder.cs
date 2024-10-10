using Fire_Emblem.Enums;
using Fire_Emblem.GameData;

namespace Fire_Emblem;

public static class UnitBuilder
{
    public static Unit CreateUnit(CharacterDataDto unitInfo, List<string> skillsNames, int teamId)
    {
        Dictionary<StatType, int> stats = CreateStatsDictionary(unitInfo);
        Dictionary<UnitStringAtribute, string> unitAttributes = CreateAttributesDictionary(unitInfo);
        Unit unit = new Unit(skillsNames, teamId, stats, unitAttributes);

        return unit;
    }

    private static Dictionary<StatType, int> CreateStatsDictionary(CharacterDataDto unitInfo)
    {
        return new Dictionary<StatType, int>
        {
            { StatType.HP, Convert.ToInt32(unitInfo.HP) },
            { StatType.Atk, Convert.ToInt32(unitInfo.Atk) },
            { StatType.Spd, Convert.ToInt32(unitInfo.Spd) },
            { StatType.Def, Convert.ToInt32(unitInfo.Def) },
            { StatType.Res, Convert.ToInt32(unitInfo.Res) }
        };
    }

    private static Dictionary<UnitStringAtribute, string> CreateAttributesDictionary(CharacterDataDto unitInfo)
    {
        return new Dictionary<UnitStringAtribute, string>
        {
            { UnitStringAtribute.Name, unitInfo.Name },
            { UnitStringAtribute.Weapon, unitInfo.Weapon },
            { UnitStringAtribute.Gender, unitInfo.Gender },
            { UnitStringAtribute.DeathQuote, unitInfo.DeathQuote }
        };
    }
}