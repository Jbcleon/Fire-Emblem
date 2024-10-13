using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters;

public class PenaltyEffectForAttack : PenaltyEffect
{
    private readonly AttackType _attackType;

    public PenaltyEffectForAttack(Unit unitToApply, int change, List<StatType> stats, AttackType attackType) : base(
        unitToApply, change, stats)
    {
        _attackType = attackType;
    }

    public override void Apply()
    {
        AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;
        foreach (StatType stat in Stats)
        {
            EffectInfoManager.AddAttackEffect(appliedEffectInfo, stat, Change, _attackType, EffectType.Penalty);
        }
    }
}