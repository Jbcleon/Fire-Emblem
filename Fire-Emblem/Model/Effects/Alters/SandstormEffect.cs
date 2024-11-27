using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class SandstormEffect : Effect
{
    public SandstormEffect(Unit unit, Priority priority) : base(unit, priority)
    {
    }

    public override void Apply()
    {
        int defBase = UnitToApply.BaseStats.GetValue(StatType.Def);
        int atkBase = UnitToApply.BaseStats.GetValue(StatType.Atk);

        int followUpDamage = CalculateFollowUpDamage(defBase);
        int atkChange = followUpDamage - atkBase;

        StatModification statModification = new StatModification(StatType.Atk, atkChange);
        ApplyStatModification(statModification, atkChange);
    }

    private int CalculateFollowUpDamage(int defBase)
    {
        return (int)Math.Floor(1.5 * defBase);
    }

    private void ApplyStatModification(StatModification statModification, int atkChange)
    {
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