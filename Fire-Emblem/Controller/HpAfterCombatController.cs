using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class HpAfterCombatController
{
    private readonly Unit[] _units;

    public HpAfterCombatController(Unit startingUnit, Unit counteringUnit)
    {
        _units = [startingUnit, counteringUnit];
    }

    public void UpdateHpAfterCombat()
    {
        foreach (Unit unit in _units)
        {
            if (IsUnitAlive(unit) && ShouldUpdateHp(unit))
            {
                int change = unit.AppliedEffectInfo.HpChangeAfterCombat;
                unit.CombatStats.AddAmountToValue(StatType.HP, change);
                EnsurePositiveHp(unit);
                EnsureMaxhp(unit);
                RoundInfoView.ShowUpdateInHp(unit, unit.AppliedEffectInfo.HpChangeAfterCombat);
            }
        }
    }

    private bool IsUnitAlive(Unit unit)
    {
        return unit.CombatStats.GetValue(StatType.HP) > 0;
    }

    private bool ShouldUpdateHp(Unit unit)
    {
        return unit.AppliedEffectInfo.HpChangeAfterCombat != 0;
    }

    private static void EnsurePositiveHp(Unit unit)
    {
        if (unit.CombatStats.GetValue(StatType.HP) <= 0)
        {
            unit.CombatStats.SetValue(StatType.HP, 1);
        }
    }

    private static void EnsureMaxhp(Unit unit)
    {
        int hpBase = unit.BaseStats.GetValue(StatType.HP);
        int currentHp = unit.CombatStats.GetValue(StatType.HP);
        if (currentHp > hpBase)
        {
            unit.CombatStats.SetValue(StatType.HP, hpBase);
        }
    }

}