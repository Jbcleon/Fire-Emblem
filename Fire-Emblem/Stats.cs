using Fire_Emblem.Enums;
using Fire_Emblem.GameData;

namespace Fire_Emblem;

public class Stats
{
    private readonly Dictionary<StatType, int> _stats;

    public Stats(CharacterDataDto unitInfo)
    {
        _stats = new Dictionary<StatType, int>
        {
            { StatType.HP, Convert.ToInt32(unitInfo.HP) },
            { StatType.Atk, Convert.ToInt32(unitInfo.Atk) },
            { StatType.Spd, Convert.ToInt32(unitInfo.Spd) },
            { StatType.Def, Convert.ToInt32(unitInfo.Def) },
            { StatType.Res, Convert.ToInt32(unitInfo.Res) }
        };
    }

    public int GetValue(StatType statType)
    {
        return _stats[statType];
    }

    public void SetValue(StatType statType, int value)
    {
        _stats[statType] = value;
    }

    public void AddAmountToValue(StatType statType, int amount)
    {
        _stats[statType] += amount;
    }

    public void SubtractAmountToValue(StatType statType, int amount)
    {
        _stats[statType] -= amount;
    }

    public Stats Clone()
    {
        Stats clonedStats = new Stats(_stats);
        return clonedStats;
    }

    private Stats(Dictionary<StatType, int> stats)
    {
        _stats = new Dictionary<StatType, int>(stats);
    }
}