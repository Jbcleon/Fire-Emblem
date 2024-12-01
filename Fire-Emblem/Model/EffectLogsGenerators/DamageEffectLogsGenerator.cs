using Fire_Emblem.Model;
using Fire_Emblem.Model.EffectLogsGenerators;

namespace Fire_Emblem.EffectLogsGenerators;

public class DamageEffectLogsGenerator : EffectLogsGenerator
{
    public DamageEffectLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        GenerateExtraDamageLogs();
        GeneratePercentDamageReductionLogs();
        GenerateAbsoluteDamageReductionLogs();
    }

    private void GenerateExtraDamageLogs()
    {
        LogIfNonZero(EffectInfo.ExtraDamageAllAttacks,
            $"{UnitName} realizará +{EffectInfo.ExtraDamageAllAttacks} daño extra en cada ataque");
        LogIfNonZero(EffectInfo.ExtraDamageFirstAttack,
            $"{UnitName} realizará +{EffectInfo.ExtraDamageFirstAttack} daño extra en su primer ataque");
        LogIfNonZero(EffectInfo.ExtraDamageFollowUp,
            $"{UnitName} realizará +{EffectInfo.ExtraDamageFollowUp} daño extra en su Follow-Up");
    }

    private void GeneratePercentDamageReductionLogs()
    {
        ApplyReductionOfReduction();
        LogIfNonZero(EffectInfo.PercentDamageReductionAllAttacks.CalculateTotalPercentDamageReduction(),
            $"{UnitName} reducirá el daño de los ataques del rival en un {Math.Round(EffectInfo.
                PercentDamageReductionAllAttacks.CalculateTotalPercentDamageReduction() * 100)}%");
        LogIfNonZero(EffectInfo.PercentDamageReductionFirstAttack.CalculateTotalPercentDamageReduction(),
            $"{UnitName} reducirá el daño del primer ataque del rival en un {Math.Round(EffectInfo.
                PercentDamageReductionFirstAttack.CalculateTotalPercentDamageReduction() * 100)}%");
        LogIfNonZero(EffectInfo.PercentDamageReductionFollowUp.CalculateTotalPercentDamageReduction(),
            $"{UnitName} reducirá el daño del Follow-Up del rival en un {Math.Round(EffectInfo.
                PercentDamageReductionFollowUp.CalculateTotalPercentDamageReduction() * 100)}%");
    }

    private void ApplyReductionOfReduction()
    {
        EffectInfo.PercentDamageReductionAllAttacks.ApplyReductionOfReductionDamage(EffectInfo
            .ReductionOfDamageReductionPercent);
        EffectInfo.PercentDamageReductionFirstAttack.ApplyReductionOfReductionDamage(EffectInfo
            .ReductionOfDamageReductionPercent);
        EffectInfo.PercentDamageReductionFollowUp.ApplyReductionOfReductionDamage(EffectInfo
            .ReductionOfDamageReductionPercent);
    }

    private void GenerateAbsoluteDamageReductionLogs()
    {
        LogIfNonZero(EffectInfo.AbsoluteDamageReduction,
            $"{UnitName} recibirá -{EffectInfo.AbsoluteDamageReduction} daño en cada ataque");
    }
}