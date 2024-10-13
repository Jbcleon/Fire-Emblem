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
        int hpLost = UnitToApply.BaseStats[StatType.HP] - UnitToApply.CombatStats[StatType.HP];
        _change = Math.Min(hpLost, MaxBonus);
    }

    public override void Apply()
    {
        AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;

        foreach (StatType stat in _statsToModify)
        {
            EffectInfoManager.AddBonus(appliedEffectInfo, stat, _change);
        }
    }
}