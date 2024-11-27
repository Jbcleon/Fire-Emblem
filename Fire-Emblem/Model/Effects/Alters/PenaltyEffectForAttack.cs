using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Model.Effects.Alters;

public class PenaltyEffectForAttack : PenaltyEffect
{
    private readonly AttackType _attackType;

    public PenaltyEffectForAttack(Unit unitToApply, int change, StatType[] stats, AttackType attackType,
        Priority priority) : base(
        unitToApply, change, stats, priority)
    {
        _attackType = attackType;
    }

    public override void Apply()
    {
        foreach (StatType stat in Stats)
        {
            StatModification statModification = new StatModification(stat, Change);
            EffectInfoManager.AddAttackPenaltyEffect(statModification, _attackType);
        }
    }
}