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
        int defBase = UnitToApply.BaseStats.GetValue(StatType.Def);
        int atkBase = UnitToApply.BaseStats.GetValue(StatType.Atk);

        int followUpDamage = (int)Math.Floor(1.5 * defBase);

        int atkChange = followUpDamage - atkBase;

        StatModification statModification = new StatModification(StatType.Atk, atkChange);

        if (atkChange > 0)
        {
            EffectInfoManager.AddAttackBonusEffect(statModification, AttackType.FollowUp);
        }
        else if (atkChange < 0)
        {
            statModification.SetValue(-atkChange);
            EffectInfoManager.AddAttackPenaltyEffect(statModification, AttackType.FollowUp);
        }
    }
}