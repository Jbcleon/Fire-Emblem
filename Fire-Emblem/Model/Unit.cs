using Fire_Emblem.CombatManagement;
using Fire_Emblem.EffectInfo;
using Fire_Emblem.Model.CombatManagement;

namespace Fire_Emblem.Model;

public class Unit
{
    public readonly Stats BaseStats;
    public readonly Skills SkillsNames;

    public readonly int TeamId;
    public readonly UnitAttributes UnitInfo;
    public Unit ActualRival;
    public AppliedEffectInfo AppliedEffectInfo;
    public int CombatAsCounteringCount = 0;
    public int CombatAsStartingCount = 0;
    public Stats CombatStats;
    public EffectLogs EffectLogs;

    public bool FirstCombatCountering = false;
    public bool FirstCombatStarting = false;
    public bool IsStarterUnit;
    public Unit LastRival;
    public bool WeaponAdvantage;

    public int GuaranteedFollowUpCount = 0;
    public int NegationFollowUpCount = 0;

    public Unit(Skills skillsNames, int teamId, Stats baseStats,
        UnitAttributes unitInfo)
    {
        UnitInfo = unitInfo;
        BaseStats = baseStats;
        TeamId = teamId;
        SkillsNames = skillsNames;
    }
}