using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class WrathEffect : Effect
{
    private const int MaxBonus = 30;
    private readonly StatType[] _statsToModify = { StatType.Atk, StatType.Spd };
    private readonly int _change;

    public WrathEffect(Unit unit) : base(unit)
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