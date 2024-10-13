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
        int spdBase = UnitToApply.BaseStats.GetValue(StatType.Spd);
        int aditionalBonus = spdBase / 4;
        StatModification statModification = new StatModification(Stats[0], aditionalBonus);
        EffectInfoManager.AddBonus(statModification);
    }
}