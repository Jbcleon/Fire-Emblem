using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class SandstormEffect : Effect
{
    public SandstormEffect(Unit unit) : base(unit)
    {
    }

    public override void Apply()
    {
        int defBase = UnitToApply.BaseStats[StatType.Def];
        int atkBase = UnitToApply.BaseStats[StatType.Atk];

        int followUpDamage = (int)Math.Floor(1.5 * defBase);

        int atkChange = followUpDamage - atkBase;

        if (atkChange > 0)
        {
            EffectInfoManager.AddAttackEffect(UnitToApply.AppliedEffectInfo, StatType.Atk, atkChange,
                AttackType.FollowUp, EffectType.Bonus);
        }
        else if (atkChange < 0)
        {
            EffectInfoManager.AddAttackEffect(UnitToApply.AppliedEffectInfo, StatType.Atk, -atkChange,
                AttackType.FollowUp, EffectType.Penalty);
        }
    }
}