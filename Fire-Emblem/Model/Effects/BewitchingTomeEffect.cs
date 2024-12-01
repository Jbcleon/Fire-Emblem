using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Model.Processors;


namespace Fire_Emblem.Model.Effects;

public class BewitchingTomeEffect : Effect
{
    public BewitchingTomeEffect(Unit unitToApply, Priority priority) : base(unitToApply, priority)
    {
    }

    public override void Apply()
    {
        int atk = UnitToApply.CombatStats.GetValue(StatType.Atk);

        double percent = GetBonus() / 100.0;

        int damageBeforeCombat = Convert.ToInt32(Math.Floor(atk * percent));
        UnitToApply.AppliedEffectInfo.DamageBeforeCombat += damageBeforeCombat;
    }

    private int GetBonus()
    {
        int bonus;
        if (HasUnitWeaponAdvantage() || HasUnitSpdAdvantage())
        {
            bonus = 40;
        }
        else
        {
            bonus = 20;
        }

        return bonus;
    }

    private bool HasUnitWeaponAdvantage()
    {
        return UnitToApply.ActualRival.WeaponAdvantage;
    }

    private bool HasUnitSpdAdvantage()
    {
        return UnitToApply.ActualRival.CombatStats.GetValue(StatType.Spd) >
               UnitToApply.CombatStats.GetValue(StatType.Spd);
    }
}