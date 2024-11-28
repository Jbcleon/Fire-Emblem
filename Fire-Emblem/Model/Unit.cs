using Fire_Emblem.CombatManagement;
using Fire_Emblem.EffectInfo;
using Fire_Emblem.Model.CombatManagement;
using Fire_Emblem.Model.EffectInfo;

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
    public EffectLogs EffectLogsBeforeCombat;

    public Stats InitialCombatStats;
    public bool FirstCombatCountering = false;
    public bool FirstCombatStarting = false;
    public bool IsStarterUnit;
    public Unit LastRival;
    public bool WeaponAdvantage;
    public bool HasAttacked;

    public Unit[] Allies;



    public Unit(Skills skillsNames, int teamId, Stats baseStats,
        UnitAttributes unitInfo)
    {
        UnitInfo = unitInfo;
        BaseStats = baseStats;
        TeamId = teamId;
        SkillsNames = skillsNames;
    }
}