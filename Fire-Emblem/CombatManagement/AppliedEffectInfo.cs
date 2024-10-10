using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public class AppliedEffectInfo
{
    public readonly Dictionary<StatType, int> Bonus = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };
    public readonly Dictionary<StatType, int> Penalty = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };
    public readonly Dictionary<StatType, bool> NeutralizedBonus = new()
    {
        { StatType.Atk, false }, { StatType.Spd, false }, { StatType.Def, false }, { StatType.Res, false }
    };
    public readonly Dictionary<StatType, bool> NeutralizedPenalty = new()
    {
        { StatType.Atk, false }, { StatType.Spd, false }, { StatType.Def, false }, { StatType.Res, false }
    };
    public readonly Dictionary<StatType, int> FirstAttackBonus = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };
    public readonly Dictionary<StatType, int> FollowUpBonus = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };
    public readonly Dictionary<StatType, int> FirstAttackPenalty = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };
    public readonly Dictionary<StatType, int> FollowUpPenalty = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };

    public readonly List<string> NeutralizedBonusEffectsMessages = new();
    public readonly List<string> NeutralizedPenaltyEffectsMessages = new();
}