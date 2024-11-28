namespace Fire_Emblem.Model.EffectLogsGenerators;

public class NeutralizeNegationFollowUpLogsGenerator : EffectLogsGenerator
{
    public NeutralizeNegationFollowUpLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        bool neutralizeNegationFollowUp = EffectInfo.NeutralizeNegationFollowUp;
        if (neutralizeNegationFollowUp)
        {
            string message = $"{UnitName} es inmune a los efectos que neutralizan su follow up activo";
            Unit.EffectLogsBeforeCombat.AddLog(message);
        }
    }
}