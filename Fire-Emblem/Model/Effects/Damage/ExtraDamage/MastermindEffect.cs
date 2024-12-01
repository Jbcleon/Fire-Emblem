using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class MastermindEffect : ExtraDamage
{
    public MastermindEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        double percentOfValue = 0.8;
        int extraDamageByBonus =
            Convert.ToInt32(Math.Floor(UnitToApply.AppliedEffectInfo.Bonus.GetTotalAmount() * percentOfValue));
        int extraDamageByRivalPenalty =
            Convert.ToInt32(Math.Floor(UnitToApply.ActualRival.AppliedEffectInfo.Penalty.GetTotalAmount() *
                                       percentOfValue));

        int extraDamage = extraDamageByRivalPenalty + extraDamageByBonus;
        EffectInfoManager.AddExtraDamage(extraDamage);
    }
}