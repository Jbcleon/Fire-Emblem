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
            AppliedEffectInfo appliedEffectInfo = UnitToApply.AppliedEffectInfo;

            int defPenalty = UnitToApply.BaseStats[StatType.Def] / 2;
            int resPenalty = UnitToApply.BaseStats[StatType.Res] / 2;


            EffectInfoManager.AddAttackEffect(appliedEffectInfo, StatType.Def, defPenalty, AttackType.FirstAttack,
                EffectType.Penalty);
            EffectInfoManager.AddAttackEffect(appliedEffectInfo, StatType.Res, resPenalty, AttackType.FirstAttack,
               EffectType.Penalty);
        }
    }
}