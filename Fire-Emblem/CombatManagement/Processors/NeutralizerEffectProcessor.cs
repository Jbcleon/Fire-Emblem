
using Fire_Emblem.Enums;

namespace Fire_Emblem.CombatManagement.Processors;

public class NeutralizerEffectProcessor
{
    private readonly EffectProcessingContext _context;

    public NeutralizerEffectProcessor(EffectProcessingContext context)
    {
        _context = context;
    }

    public void ProcessNeutralizedEffects()
    {
        ProcessNeutralizedBonus();
        ProcessNeutralizedPenalty();
    }

    private void ProcessNeutralizedBonus()
    {
        foreach (StatType stat in _context.EffectInfo.Bonus.GetKeys())
        {
            if (_context.EffectInfo.NeutralizedBonus.GetValue(stat))
            {
                NeutralizeStatBonus(stat);
                _context.EffectInfo.NeutralizedBonusEffectsMessages.AddMessage($"Los bonus de {stat} de {_context.UnitName} fueron neutralizados");
            }
        }
    }

    private void ProcessNeutralizedPenalty()
    {
        foreach (StatType stat in _context.EffectInfo.Penalty.GetKeys())
        {
            if (_context.EffectInfo.NeutralizedPenalty.GetValue(stat))
            {
                NeutralizeStatPenalty(stat);
                _context.EffectInfo.NeutralizedPenaltyEffectsMessages.AddMessage($"Los penalty de {stat} de {_context.UnitName} fueron neutralizados");
            }
        }
    }

    private void NeutralizeStatBonus(StatType stat)
    {
        _context.EffectInfo.Bonus.SetValueToZero(stat);
        _context.EffectInfo.FirstAttackBonus.SetValueToZero(stat);
        _context.EffectInfo.FollowUpBonus.SetValueToZero(stat);
    }

    private void NeutralizeStatPenalty(StatType stat)
    {
        _context.EffectInfo.Penalty.SetValueToZero(stat);
        _context.EffectInfo.FirstAttackPenalty.SetValueToZero(stat);
        _context.EffectInfo.FollowUpPenalty.SetValueToZero(stat);
    }
}
