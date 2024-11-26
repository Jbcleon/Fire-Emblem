using Fire_Emblem.Model;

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
        LogIfNonZero(EffectInfo.PercentDamageReductionAllAttacks,
            $"{UnitName} reducirá el daño de los ataques del rival en un {Math.Round(EffectInfo.PercentDamageReductionAllAttacks * 100)}%");
        LogIfNonZero(EffectInfo.PercentDamageReductionFirstAttack,
            $"{UnitName} reducirá el daño del primer ataque del rival en un {Math.Round(EffectInfo.PercentDamageReductionFirstAttack * 100)}%");
        LogIfNonZero(EffectInfo.PercentDamageReductionFollowUp,
            $"{UnitName} reducirá el daño del Follow-Up del rival en un {Math.Round(EffectInfo.PercentDamageReductionFollowUp * 100)}%");
    }

    private void GenerateAbsoluteDamageReductionLogs()
    {
        LogIfNonZero(EffectInfo.AbsoluteDamageReduction,
            $"{UnitName} recibirá -{EffectInfo.AbsoluteDamageReduction} daño en cada ataque");
    }

    private void LogIfNonZero(double value, string message)
    {
        if (value != 0)
        {
            Unit.EffectLogs.AddLog(message);
        }
    }
}