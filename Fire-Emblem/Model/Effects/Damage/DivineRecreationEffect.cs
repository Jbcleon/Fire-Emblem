using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Damage;

public class DivineRecreationEffect : Effect
{
    public DivineRecreationEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        firstAttack.Apply();


        DamageCalculator damageCalculator = new DamageCalculator(UnitToApply.ActualRival, UnitToApply);
        int rivalDamage = damageCalculator.GetDamageOfUnit();

        int reducedDamage = firstAttack.GetAdjustedDamageByEffects(UnitToApply.ActualRival, UnitToApply, rivalDamage);
        int rivalExtraDamageAllAttacks = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageAllAttacks;
        int rivalExtraDamageFirstAttack = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageFirstAttack;
        int finalDamage = rivalDamage + rivalExtraDamageAllAttacks + rivalExtraDamageFirstAttack - reducedDamage;
        int damageTotalReduction = Math.Max(0, finalDamage);

        EffectInfoManager.AddAttackExtraDamage(damageTotalReduction,
            UnitToApply.IsStarterUnit ? AttackType.FollowUp : AttackType.FirstAttack);
        firstAttack.Revert();
    }
}