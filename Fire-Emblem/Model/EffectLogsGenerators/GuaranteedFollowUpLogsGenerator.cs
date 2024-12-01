namespace Fire_Emblem.Model.EffectLogsGenerators;

public class GuaranteedFollowUpLogsGenerator : EffectLogsGenerator
{
    public GuaranteedFollowUpLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        int guaranteedFollowUp = EffectInfo.GuaranteedFollowUpCount;
        LogIfNonZero(guaranteedFollowUp,
            $"{UnitName} tiene {guaranteedFollowUp} efecto(s) que garantiza(n) su follow up activo(s)");
        ;
    }
}