using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.EffectLogsGenerators;

public class AlterEffectLogsesGenerator : EffectLogsGenerator
{
    public AlterEffectLogsesGenerator(Unit unit) : base(unit)
    {
    }

    public override void GenerateLogs()
    {
        GenerateAlterEffectLog(EffectInfo.Bonus, EffectType.Bonus, "");
        GenerateAlterEffectLog(EffectInfo.FirstAttackBonus, EffectType.Bonus, " en su primer ataque");
        GenerateAlterEffectLog(EffectInfo.FollowUpBonus, EffectType.Bonus, " en su Follow-Up");

        GenerateAlterEffectLog(EffectInfo.Penalty, EffectType.Penalty, "");
        GenerateAlterEffectLog(EffectInfo.FirstAttackPenalty, EffectType.Penalty, " en su primer ataque");
        GenerateAlterEffectLog(EffectInfo.FollowUpPenalty, EffectType.Penalty, " en su Follow-Up");
    }


    private void GenerateAlterEffectLog(AlterEffectInfo effect, EffectType effectType, string context)
    {
        string sign = effectType == EffectType.Bonus ? "+" : "-";

        foreach (StatType statType in effect.GetKeys())
        {
            int value = effect.GetValue(statType);
            if (value != 0)
            {
                Unit.EffectLogs.AddLog($"{UnitName} obtiene {statType}{sign}{value}{context}");
            }
        }
    }
}