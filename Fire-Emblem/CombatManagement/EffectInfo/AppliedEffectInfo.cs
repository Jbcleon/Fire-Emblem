namespace Fire_Emblem.CombatManagement.EffectInfo;

public class AppliedEffectInfo
{
    public readonly AlterEffectInfo Bonus = new AlterEffectInfo();
    public readonly AlterEffectInfo Penalty = new AlterEffectInfo();

    public readonly NeutralizerEffectInfo NeutralizedBonus = new NeutralizerEffectInfo();
    public readonly NeutralizerEffectInfo NeutralizedPenalty = new NeutralizerEffectInfo();

    public readonly AlterEffectInfo FirstAttackBonus = new AlterEffectInfo();
    public readonly AlterEffectInfo FollowUpBonus = new AlterEffectInfo();
    public readonly AlterEffectInfo FirstAttackPenalty = new AlterEffectInfo();
    public readonly AlterEffectInfo FollowUpPenalty = new AlterEffectInfo();

    public readonly NeutralizedMessages NeutralizedBonusEffectsMessages = new NeutralizedMessages();
    public readonly NeutralizedMessages NeutralizedPenaltyEffectsMessages = new NeutralizedMessages();

    public int ExtraDamageAllAttacks = 0;
    public int ExtraDamageFirstAttack = 0;
    public int ExtraDamageFollowUp = 0;

    public double PercentDamageReductionAllAttacks = 0;
    public double PercentDamageReductionFirstAttack = 0;
    public double PercentDamageReductionFollowUp = 0;


    public int AbsoluteDamageReduction = 0;
}