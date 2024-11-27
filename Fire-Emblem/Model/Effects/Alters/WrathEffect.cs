using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class WrathEffect : Effect
{
    private const int MaxBonus = 30;
    private readonly int _change;
    private readonly StatType[] _statsToModify = { StatType.Atk, StatType.Spd };

    public WrathEffect(Unit unit, Priority priority) : base(unit, priority)
    {
        int hpLost = UnitToApply.BaseStats.GetValue(StatType.HP) - UnitToApply.CombatStats.GetValue(StatType.HP);
        _change = Math.Min(hpLost, MaxBonus);
    }

    public override void Apply()
    {
        foreach (StatType stat in _statsToModify)
        {
            StatModification statModification = new StatModification(stat, _change);
            EffectInfoManager.AddBonus(statModification);
        }
    }
}