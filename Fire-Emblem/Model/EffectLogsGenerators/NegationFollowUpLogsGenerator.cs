namespace Fire_Emblem.Model.EffectLogsGenerators;

public class NegationFollowUpLogsGenerator : EffectLogsGenerator
{
    public NegationFollowUpLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        int negationFollowUpCount = EffectInfo.NegationFollowUpCount;
        LogIfNonZero(negationFollowUpCount,
            $"{UnitName} tiene {negationFollowUpCount} efecto(s) que neutraliza(n) su follow up activo(s)");
    }
}