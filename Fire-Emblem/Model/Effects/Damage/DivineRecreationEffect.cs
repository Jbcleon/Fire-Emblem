using Fire_Emblem.CombatManagement;
using Fire_Emblem.Effects;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Model.Processors;
using Fire_Emblem.Processors;

namespace Fire_Emblem.Model.Effects.Damage;

public class DivineRecreationEffect : Effect
{
    public DivineRecreationEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        ApplyFirstAttackEffect();
        int finalDamage = CalculateFinalDamage();
        AddExtraDamage(finalDamage);
    }

    private void ApplyFirstAttackEffect()
    {
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        firstAttack.Apply();
        firstAttack.Revert();
    }

    private int CalculateFinalDamage()
    {
        DamageCalculator damageCalculator = new DamageCalculator(UnitToApply.ActualRival, UnitToApply);
        int rivalDamage = damageCalculator.GetDamageOfUnit();
        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        int reducedDamage = firstAttack.GetAdjustedDamageByEffects(UnitToApply.ActualRival, UnitToApply, rivalDamage);
        int rivalExtraDamageAllAttacks = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageAllAttacks;
        int rivalExtraDamageFirstAttack = UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageFirstAttack;
        int finalDamage = rivalDamage + rivalExtraDamageAllAttacks + rivalExtraDamageFirstAttack - reducedDamage;
        return Math.Max(0, finalDamage);
    }

    private void AddExtraDamage(int finalDamage)
    {
        EffectInfoManager.AddAttackExtraDamage(finalDamage,
            UnitToApply.IsStarterUnit ? AttackType.FollowUp : AttackType.FirstAttack);
    }
}