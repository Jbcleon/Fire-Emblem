using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class PerceptiveEffect : BonusEffect
{
    public PerceptiveEffect(Unit unitToApply, Priority priority) : base(unitToApply, change: 12, [StatType.Spd],
        priority)
    {
    }

    public override void Apply()
    {
        base.Apply();
        AddSpeedBonus();
    }

    private void AddSpeedBonus()
    {
        int spdBase = UnitToApply.BaseStats.GetValue(StatType.Spd);
        int additionalBonus = spdBase / 4;
        StatModification statModification = new StatModification(Stats[0], additionalBonus);
        EffectInfoManager.AddBonus(statModification);
    }
}