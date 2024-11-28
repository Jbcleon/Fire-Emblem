using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class HpAbovePercentCondition : ICondition
{
    private readonly int _percent;
    private readonly Unit _unit;

    public HpAbovePercentCondition(Unit unit, int percent)
    {
        _unit = unit;
        _percent = percent;
    }

    public bool IsMet()
    {
        int currentHp = _unit.InitialCombatStats.GetValue(StatType.HP);
        int maxHp = _unit.BaseStats.GetValue(StatType.HP);

        double hpPercent = Math.Round((double)currentHp / maxHp, 2);


        return hpPercent >= (_percent / 100.0);
    }
}