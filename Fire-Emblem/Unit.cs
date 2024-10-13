using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem;

public class Unit
{
    public Dictionary<StatType, int> BaseStats;
    public Dictionary<StatType, int> CombatStats;
    public readonly Dictionary<UnitStringAtribute, string> UnitInfo;

    public readonly int TeamId;
    public readonly Skills SkillsNames;
    public bool IsStarterUnit;
    public Unit ActualRival;
    public Unit LastRival = null!;
    public AppliedEffectInfo AppliedEffectInfo;

    public Unit(Skills skillsNames, int teamId, Dictionary<StatType, int> baseStats,
        Dictionary<UnitStringAtribute, string> unitInfo)
    {
        UnitInfo = unitInfo;
        BaseStats = baseStats;
        TeamId = teamId;
        SkillsNames = skillsNames;
    }
}