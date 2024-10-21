
using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;

namespace Fire_Emblem;

public class Unit
{
    public readonly Stats BaseStats;
    public Stats CombatStats;
    public readonly UnitAttributes UnitInfo;
    public EffectLogs EffectLogs;
    public bool WeaponAdvantage;
    public int CombatAsStartingCount = 0;
    public int CombatAsCounteringCount = 0;

    public bool FirstCombatCountering = false;
    public bool FirstCombatStarting = false;

    public readonly int TeamId;
    public readonly Skills SkillsNames;
    public bool IsStarterUnit;
    public Unit ActualRival;
    public Unit LastRival = null!;
    public AppliedEffectInfo AppliedEffectInfo;

    public Unit(Skills skillsNames, int teamId, Stats baseStats,
        UnitAttributes unitInfo)
    {
        UnitInfo = unitInfo;
        BaseStats = baseStats;
        TeamId = teamId;
        SkillsNames = skillsNames;
    }
}