using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class PerceptiveEffect : BonusEffect
{
    public PerceptiveEffect(Unit unitToApply) : base(unitToApply, change: 12, [StatType.Spd])
    {
    }

    public override void Apply()
    {
        base.Apply();
        AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;
        int spdBase = UnitToApply.BaseStats[StatType.Spd];
        int aditionalBonus = spdBase / 4;
        EffectInfoManager.AddBonus(appliedEffectInfo, Stats[0], aditionalBonus);
    }
}