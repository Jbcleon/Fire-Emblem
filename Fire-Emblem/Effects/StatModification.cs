using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects;

public class StatModification
{
    private StatType _stat;
    private int _value;

    public StatModification(StatType stat, int value)
    {
        _stat = stat;
        _value = value;
    }

    public void ModifyValue(int amount)
    {
        _value += amount;
    }

    public void SetValue(int newValue)
    {
        _value = newValue;
    }

    public int  GetValue()
    {
        return _value;
    }


    public StatType GetStat()
    {
        return _stat;
    }

    public void SetStat(StatType statType)
    {
        _stat = statType;
    }
}