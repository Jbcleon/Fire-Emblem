namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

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
        LogIfNonZero(EffectInfo.ExtraDamageAllAttacks, $"{UnitName} realizará +{EffectInfo.ExtraDamageAllAttacks} daño extra en cada ataque");
        LogIfNonZero(EffectInfo.ExtraDamageFirstAttack, $"{UnitName} realizará +{EffectInfo.ExtraDamageFirstAttack} daño extra en su primer ataque");
        LogIfNonZero(EffectInfo.ExtraDamageFollowUp, $"{UnitName} realizará +{EffectInfo.ExtraDamageFollowUp} daño extra en su Follow-Up");
    }

    private void GeneratePercentDamageReductionLogs()
    {
        LogIfNotDefault(EffectInfo.PercentDamageReductionAllAttacks, 1, $"{UnitName} reducirá el daño de los ataques del rival en un {EffectInfo.PercentDamageReductionAllAttacks:P0}");
        LogIfNotDefault(EffectInfo.PercentDamageReductionFirstAttack, 1, $"{UnitName} reducirá el daño del primer ataque del rival en un {EffectInfo.PercentDamageReductionFirstAttack:P0}");
        LogIfNotDefault(EffectInfo.PercentDamageReductionFollowUp, 1, $"{UnitName} reducirá el daño del Follow-Up del rival en un {EffectInfo.PercentDamageReductionFollowUp:P0}");
    }

    private void GenerateAbsoluteDamageReductionLogs()
    {
        LogIfNonZero(EffectInfo.AbsoluteDamageReduction, $"{UnitName} recibirá -{EffectInfo.AbsoluteDamageReduction} daño en cada ataque");
    }

    private void LogIfNonZero(int value, string message)
    {
        if (value != 0)
        {
            Unit.EffectLogs.AddLog(message);
        }
    }

    private void LogIfNotDefault(double value, double defaultValue, string message)
    {
        if (value != defaultValue)
        {
            Unit.EffectLogs.AddLog(message);
        }
    }
}
