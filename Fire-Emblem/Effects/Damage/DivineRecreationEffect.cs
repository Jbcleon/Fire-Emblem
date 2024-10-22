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
        //RoundInfoView.Print($"Calculando daño extra para {UnitToApply.UnitInfo.GetAttribute(UnitStringAtribute.Name)}");

        IAttackEffectProcessor firstAttack = new FirstAttackEffectProcessor(UnitToApply.ActualRival, UnitToApply);
        firstAttack.Apply();


        DamageCalculator damageCalculator = new DamageCalculator(UnitToApply.ActualRival, UnitToApply);
        int damage = damageCalculator.GetDamageOfUnit();
        //RoundInfoView.Print($"Damage inicial del rival {UnitToApply.ActualRival.UnitInfo.GetAttribute(UnitStringAtribute.Name)} = {damage}");

        damage += UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageAllAttacks;
        damage += UnitToApply.ActualRival.AppliedEffectInfo.ExtraDamageFirstAttack;

        //RoundInfoView.Print($"Damage inicial + extra del rival {UnitToApply.ActualRival.UnitInfo.GetAttribute(UnitStringAtribute.Name)} = {damage}");

        double reductionAllAttacks = UnitToApply.AppliedEffectInfo.PercentDamageReductionAllAttacks;
        double reductionFirstAttack = UnitToApply.AppliedEffectInfo.PercentDamageReductionFirstAttack;
        double newDamage = damage * (1 - reductionAllAttacks) * (1 - reductionFirstAttack);
        newDamage = Math.Round(newDamage, 9);
        int finalDamage = Convert.ToInt32(Math.Floor(newDamage));
        finalDamage -= UnitToApply.AppliedEffectInfo.AbsoluteDamageReduction;
        finalDamage = GetValidDamage(finalDamage);

        //RoundInfoView.Print($"Damage final del rival {UnitToApply.ActualRival.UnitInfo.GetAttribute(UnitStringAtribute.Name)} = {finalDamage}");

        int damageTotalReduction = Math.Max(0, damage - finalDamage);


        //RoundInfoView.Print($"Extra damage para {UnitToApply.UnitInfo.GetAttribute(UnitStringAtribute.Name)} = {damageTotalReduction}");

        EffectInfoManager.AddAttackExtraDamage(damageTotalReduction, UnitToApply.IsStarterUnit ? AttackType.FollowUp : AttackType.FirstAttack);
        firstAttack.Revert();
    }
    private int  GetValidDamage(int damage)
    {
        return damage < 0 ? 0 : damage;
    }
}