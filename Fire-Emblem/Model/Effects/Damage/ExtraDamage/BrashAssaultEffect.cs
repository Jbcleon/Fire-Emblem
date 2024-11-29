using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Views;

namespace Fire_Emblem.Model.Effects.Damage.ExtraDamage;

public class BrashAssaultEffect : Effect
{
    public BrashAssaultEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        firstAttack.Apply();
        DamageCalculator damageCalculator = new DamageCalculator(UnitToApply.ActualRival, UnitToApply);
        int rivalDamage = damageCalculator.GetDamageOfUnit();
        rivalDamage += UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageAllAttacks;
        rivalDamage += UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageFollowUp;
        int extraDamageFollowUp = Convert.ToInt32(Math.Floor(rivalDamage * 0.3));
        firstAttack.Revert();
        EffectInfoManager.AddAttackExtraDamage(extraDamageFollowUp, AttackType.FollowUp);

    }
}