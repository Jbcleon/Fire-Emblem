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
                UnitCombatStatsManager.HandleHpChange(unit, unit.AppliedEffectInfo.HpChangeAfterCombat);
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

}