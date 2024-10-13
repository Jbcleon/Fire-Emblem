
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
            int defPenalty = UnitToApply.BaseStats.GetValue(StatType.Def)/ 2;
            int resPenalty = UnitToApply.BaseStats.GetValue(StatType.Res)/ 2;


            StatModification firstStatModification = new StatModification(StatType.Def, defPenalty);
            EffectInfoManager.AddAttackEffect( firstStatModification, AttackType.FirstAttack,
                EffectType.Penalty);


            StatModification secondStatModification = new StatModification(StatType.Res, resPenalty);
            EffectInfoManager.AddAttackEffect(secondStatModification, AttackType.FirstAttack,
               EffectType.Penalty);
        }
    }
}