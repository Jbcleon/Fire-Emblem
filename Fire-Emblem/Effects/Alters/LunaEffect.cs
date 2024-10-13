using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.EffectInfo;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Effects.Alters
{
    public class LunaEffect : PenaltyEffect
    {
        public LunaEffect(Unit unit) : base(unit, 0, new List<StatType> { StatType.Def, StatType.Res })
        {
        }

        public override void Apply()
        {
            int defPenalty = UnitToApply.BaseStats[StatType.Def] / 2;
            int resPenalty = UnitToApply.BaseStats[StatType.Res] / 2;


            EffectInfoManager.AddAttackEffect(StatType.Def, defPenalty, AttackType.FirstAttack,
                EffectType.Penalty);
            EffectInfoManager.AddAttackEffect(StatType.Res, resPenalty, AttackType.FirstAttack,
               EffectType.Penalty);
        }
    }
}