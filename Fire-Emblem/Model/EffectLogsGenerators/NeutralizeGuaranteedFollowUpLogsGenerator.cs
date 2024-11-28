namespace Fire_Emblem.Model.EffectLogsGenerators;

public class NeutralizeGuaranteedFollowUpLogsGenerator : EffectLogsGenerator
{
    public NeutralizeGuaranteedFollowUpLogsGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        bool neutralizeGuaranteedFollowUp = EffectInfo.NeutralizeGuaranteedFollowUp;
        if (neutralizeGuaranteedFollowUp)
        {
            string message = $"{UnitName} es inmune a los efectos que garantizan su follow up activo";
            Unit.EffectLogsBeforeCombat.AddLog(message);
        }
    }
}