using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public class EffectLogGenerator
{
    private readonly EffectProcessingContext _context;

    public EffectLogGenerator(EffectProcessingContext context)
    {
        _context = context;
    }

    public void GenerateAlterEffectLogs()
    {
        GenerateAlterEffectLog(_context.EffectInfo.Bonus, EffectType.Bonus, "");
        GenerateAlterEffectLog(_context.EffectInfo.FirstAttackBonus, EffectType.Bonus, " en su primer ataque");
        GenerateAlterEffectLog(_context.EffectInfo.FollowUpBonus, EffectType.Bonus, " en su Follow-Up");

        GenerateAlterEffectLog(_context.EffectInfo.Penalty, EffectType.Penalty, "");
        GenerateAlterEffectLog(_context.EffectInfo.FirstAttackPenalty, EffectType.Penalty, " en su primer ataque");
        GenerateAlterEffectLog(_context.EffectInfo.FollowUpPenalty, EffectType.Penalty, " en su Follow-Up");
    }

    private void GenerateAlterEffectLog(AlterEffectInfo effect, EffectType effectType, string context)
    {
        string sign = effectType == EffectType.Bonus ? "+" : "-";

        foreach (StatType statType in effect.GetKeys())
        {
            int value = effect.GetValue(statType);
            if (value != 0)
            {
                _context.Unit.EffectLogs.AddLog($"{_context.UnitName} obtiene {statType}{sign}{value}{context}");
            }
        }
    }

    public void GenerateNeutralizeEffectLogs()
    {
        IEnumerable<string> logs = _context.EffectInfo.NeutralizedBonusEffectsMessages.GetMessages()
            .Concat(_context.EffectInfo.NeutralizedPenaltyEffectsMessages.GetMessages());

        foreach (string log in logs)
        {
            _context.Unit.EffectLogs.AddLog($"{log}");
        }
    }
}
