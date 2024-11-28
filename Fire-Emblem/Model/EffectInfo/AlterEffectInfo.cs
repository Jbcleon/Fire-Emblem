using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.EffectInfo;

public class AlterEffectInfo
{
    private Dictionary<StatType, int> _alterEffect = new()
    {
        { StatType.Atk, 0 }, { StatType.Spd, 0 }, { StatType.Def, 0 }, { StatType.Res, 0 }
    };

    public int GetValue(StatType statType)
    {
        return _alterEffect[statType];
    }

    public void AddValue(StatType statType, int value)
    {
        _alterEffect[statType] += value;
    }

    public void SetValueToZero(StatType statType)
    {
        _alterEffect[statType] = 0;
    }

    public IEnumerable<StatType> GetKeys()
    {
        return _alterEffect.Keys.AsEnumerable();
    }

    public int GetTotalAmount()
    {
        return _alterEffect.Values.Sum();
    }
}