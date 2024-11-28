using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects;

public class TrueDragonWallEffect : Effect
{
    public TrueDragonWallEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int resDifference = CalculateResDifference();
        ApplyDamageReduction(resDifference);
    }

    private int CalculateResDifference()
    {
        int resUnit = UnitToApply.CombatStats.GetValue(StatType.Res);
        int resRival = UnitToApply.ActualRival.CombatStats.GetValue(StatType.Res);
        return resUnit - resRival;
    }

    private void ApplyDamageReduction(int resDifference)
    {
        double firstAttackReduction = Math.Min(resDifference * 6, 60) / 100.0;
        double followUpReduction = Math.Min(resDifference * 4, 40) / 100.0;

        EffectInfoManager.AddAttackPercentDamageReduction(firstAttackReduction, AttackType.FirstAttack);
        EffectInfoManager.AddAttackPercentDamageReduction(followUpReduction, AttackType.FollowUp);
    }
}