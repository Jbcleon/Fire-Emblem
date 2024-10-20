using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement;

public class EffectLogGenerator
{
    private readonly Unit _unit;
    private readonly AppliedEffectInfo _effectInfo;
    private readonly string _unitName;

    public EffectLogGenerator(Unit unit)
    {
        _unit = unit;
        _effectInfo = _unit.AppliedEffectInfo;
        _unitName = unit.UnitInfo.GetAttribute(UnitStringAtribute.Name);

    }

    public void GenerateAlterEffectLogs()
    {
        GenerateAlterEffectLog(_effectInfo.Bonus, EffectType.Bonus, "");
        GenerateAlterEffectLog(_effectInfo.FirstAttackBonus, EffectType.Bonus, " en su primer ataque");
        GenerateAlterEffectLog(_effectInfo.FollowUpBonus, EffectType.Bonus, " en su Follow-Up");

        GenerateAlterEffectLog(_effectInfo.Penalty, EffectType.Penalty, "");
        GenerateAlterEffectLog(_effectInfo.FirstAttackPenalty, EffectType.Penalty, " en su primer ataque");
        GenerateAlterEffectLog(_effectInfo.FollowUpPenalty, EffectType.Penalty, " en su Follow-Up");
    }

    private void GenerateAlterEffectLog(AlterEffectInfo effect, EffectType effectType, string context)
    {
        string sign = effectType == EffectType.Bonus ? "+" : "-";

        foreach (StatType statType in effect.GetKeys())
        {
            int value = effect.GetValue(statType);
            if (value != 0)
            {
                _unit.EffectLogs.AddLog($"{_unitName} obtiene {statType}{sign}{value}{context}");
            }
        }
    }

    public void GenerateNeutralizeEffectLogs()
    {
        IEnumerable<string> logs = _effectInfo.NeutralizedBonusEffectsMessages.GetMessages()
            .Concat(_effectInfo.NeutralizedPenaltyEffectsMessages.GetMessages());

        foreach (string log in logs)
        {
            _unit.EffectLogs.AddLog($"{log}");
        }
    }
}
