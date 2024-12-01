using Fire_Emblem.EffectInfo;
using Fire_Emblem.Model.CombatManagement;

namespace Fire_Emblem.Model.EffectInfo;

public class AppliedEffectInfo
{
    public readonly AlterEffectInfo Bonus = new AlterEffectInfo();

    public readonly AlterEffectInfo FirstAttackBonus = new AlterEffectInfo();
    public readonly AlterEffectInfo FirstAttackPenalty = new AlterEffectInfo();
    public readonly AlterEffectInfo FollowUpBonus = new AlterEffectInfo();
    public readonly AlterEffectInfo FollowUpPenalty = new AlterEffectInfo();

    public readonly NeutralizerEffectInfo NeutralizedBonus = new NeutralizerEffectInfo();

    public readonly NeutralizedLogs NeutralizedBonusEffectsLogs = new NeutralizedLogs();
    public readonly NeutralizerEffectInfo NeutralizedPenalty = new NeutralizerEffectInfo();
    public readonly NeutralizedLogs NeutralizedPenaltyEffectsLogs = new NeutralizedLogs();
    public readonly AlterEffectInfo Penalty = new AlterEffectInfo();


    public int AbsoluteDamageReduction = 0;

    public int ExtraDamageAllAttacks = 0;
    public int ExtraDamageFirstAttack = 0;
    public int ExtraDamageFollowUp = 0;

    public readonly PercentDamageReductionCollection PercentDamageReductionAllAttacks =
        new PercentDamageReductionCollection();

    public readonly PercentDamageReductionCollection PercentDamageReductionFirstAttack =
        new PercentDamageReductionCollection();

    public readonly PercentDamageReductionCollection PercentDamageReductionFollowUp =
        new PercentDamageReductionCollection();

    public int GuaranteedFollowUpCount = 0;

    public int NegationFollowUpCount = 0;

    public bool NeutralizeGuaranteedFollowUp = false;

    public bool NeutralizeNegationFollowUp = false;

    public double PercentOfHealing = 0;

    public int HpChangeAfterCombat = 0;

    public int DamageBeforeCombat = 0;

    public bool DeniedCounterAttack = false;

    public bool NeutralizeDeniedCounterAttack = false;

    public double ReductionOfDamageReductionPercent = 1;
}