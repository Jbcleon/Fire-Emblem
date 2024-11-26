using Fire_Emblem.EffectInfo;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.EffectInfo;

namespace Fire_Emblem.Processors;

public class NeutralizerEffectProcessor
{
    private readonly AppliedEffectInfo _effectInfo;
    private readonly Unit _unit;
    private readonly string _unitName;

    public NeutralizerEffectProcessor(Unit unit)
    {
        _unit = unit;
        _effectInfo = _unit.AppliedEffectInfo;
        _unitName = unit.UnitInfo.GetAttribute(UnitStringAtribute.Name);
    }

    public void ProcessNeutralizedEffects()
    {
        ProcessNeutralizedBonus();
        ProcessNeutralizedPenalty();
    }

    private void ProcessNeutralizedBonus()
    {
        foreach (StatType stat in _effectInfo.Bonus.GetKeys())
        {
            if (_effectInfo.NeutralizedBonus.GetValue(stat))
            {
                NeutralizeStatBonus(stat);
                _effectInfo.NeutralizedBonusEffectsLogs.AddMessage(
                    $"Los bonus de {stat} de {_unitName} fueron neutralizados");
            }
        }
    }

    private void ProcessNeutralizedPenalty()
    {
        foreach (StatType stat in _effectInfo.Penalty.GetKeys())
        {
            if (_effectInfo.NeutralizedPenalty.GetValue(stat))
            {
                NeutralizeStatPenalty(stat);
                _effectInfo.NeutralizedPenaltyEffectsLogs.AddMessage(
                    $"Los penalty de {stat} de {_unitName} fueron neutralizados");
            }
        }
    }

    private void NeutralizeStatBonus(StatType stat)
    {
        _effectInfo.Bonus.SetValueToZero(stat);
        _effectInfo.FirstAttackBonus.SetValueToZero(stat);
        _effectInfo.FollowUpBonus.SetValueToZero(stat);
    }

    private void NeutralizeStatPenalty(StatType stat)
    {
        _effectInfo.Penalty.SetValueToZero(stat);
        _effectInfo.FirstAttackPenalty.SetValueToZero(stat);
        _effectInfo.FollowUpPenalty.SetValueToZero(stat);
    }
}