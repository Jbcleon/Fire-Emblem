using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class DamageBeforeCombatController
{

    private readonly Unit[] _units;

    public DamageBeforeCombatController(Unit startingUnit, Unit counteringUnit)
    {
        _units = new Unit[] { startingUnit, counteringUnit };
    }

    public void HandleDamageBeforeCombat()
    {
        foreach (Unit unit in _units)
        {
            if (ShoulApplyDamage(unit))
            {
                int damage = unit.AppliedEffectInfo.DamageBeforeCombat;
                UnitCombatStatsManager.HandleHpChange(unit, -damage);
                EnsurePositiveHp(unit);
                RoundInfoView.ShowDamageBeforeCombat(unit, damage);
            }
        }
    }

    private bool ShoulApplyDamage(Unit unit)
    {
        return unit.AppliedEffectInfo.DamageBeforeCombat != 0;
    }

    private static void EnsurePositiveHp(Unit unit)
    {
        if (unit.CombatStats.GetValue(StatType.HP) <= 0)
        {
            unit.CombatStats.SetValue(StatType.HP, 1);
        }
    }
}