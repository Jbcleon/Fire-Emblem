using Fire_Emblem.EffectLogsGenerators;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.EffectInfo;

namespace Fire_Emblem.Model.EffectLogsGenerators;

public class AlterEffectLogsGenerator : EffectLogsGenerator
{
    public AlterEffectLogsGenerator(Unit unit) : base(unit)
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
                Unit.EffectLogsBeforeCombat.AddLog($"{UnitName} obtiene {statType}{sign}{value}{context}");
            }
        }
    }
}