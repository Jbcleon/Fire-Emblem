using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectInfo;

public class NeutralizerEffectInfo
{
    private readonly Dictionary<StatType, bool> _neutralizedEffect = new()
    {
        { StatType.Atk, false }, { StatType.Spd, false }, { StatType.Def, false }, { StatType.Res, false }
    };

    public void SetNeutralizedStat(StatType statType)
    {
        _neutralizedEffect[statType] = true;
    }

    public bool GetValue(StatType statType)
    {
        return _neutralizedEffect[statType];
    }
}