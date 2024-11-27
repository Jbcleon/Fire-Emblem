using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Enums;

namespace Fire_Emblem.Effects.Alters;

public class BonusEffectForAttack : BonusEffect
{
    private readonly AttackType _attackType;

    public BonusEffectForAttack(Unit unitToApply, int change, StatType[] stats, AttackType attackType,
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
            EffectInfoManager.AddAttackBonusEffect(statModification, _attackType);
        }
    }
}