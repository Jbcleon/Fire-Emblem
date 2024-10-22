using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Effects.Damage;

public class DivineRecreationEffect : Effect
{
    public DivineRecreationEffect(Unit unitToApply) : base(unitToApply)
    {
    }

    public override void Apply()
    {
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        firstAttack.Apply();


        var damageCalculator = new DamageCalculator(UnitToApply.ActualRival, UnitToApply);
        var rivalDamage = damageCalculator.GetDamageOfUnit();

        var reducedDamage = firstAttack.GetAdjustedDamageByEffects(UnitToApply.ActualRival, UnitToApply, rivalDamage);
        var rivalExtraDamageAllAttacks = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageAllAttacks;
        var rivalExtraDamageFirstAttack = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageFirstAttack;
        var finalDamage = rivalDamage + rivalExtraDamageAllAttacks + rivalExtraDamageFirstAttack - reducedDamage;
        var damageTotalReduction = Math.Max(0, finalDamage);

        EffectInfoManager.AddAttackExtraDamage(damageTotalReduction,
            UnitToApply.IsStarterUnit ? AttackType.FollowUp : AttackType.FirstAttack);
        firstAttack.Revert();
    }
}