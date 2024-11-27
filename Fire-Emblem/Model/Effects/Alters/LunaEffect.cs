using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class LunaEffect : PenaltyEffect
{
    public LunaEffect(Unit unit, Priority priority) : base(unit, 0, new StatType[] { StatType.Def, StatType.Res },
        priority)
    {
    }

    public override void Apply()
    {
        ApplyPenalty(StatType.Def);
        ApplyPenalty(StatType.Res);
    }

    private void ApplyPenalty(StatType statType)
    {
        int penalty = UnitToApply.BaseStats.GetValue(statType) / 2;
        StatModification statModification = new StatModification(statType, penalty);
        EffectInfoManager.AddAttackPenaltyEffect(statModification, AttackType.FirstAttack);
    }
}