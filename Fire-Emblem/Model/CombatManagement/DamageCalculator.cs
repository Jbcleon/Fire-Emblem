using Fire_Emblem.Enums;
using Fire_Emblem.Model;
using Fire_Emblem.Model.CombatManagement;

namespace Fire_Emblem.CombatManagement;

public class DamageCalculator
{
    private readonly Unit _attackingUnit;
    private readonly Unit _defensiveUnit;

    public DamageCalculator(Unit attackingUnit, Unit defensiveUnit)
    {
        _attackingUnit = attackingUnit;
        _defensiveUnit = defensiveUnit;
    }

    public int GetDamageOfUnit()
    {
        int defensiveStat = GetDefensiveStat();
        WeaponTriangle weaponTriangle = new WeaponTriangle(_attackingUnit, _defensiveUnit);
        double attackValue = _attackingUnit.CombatStats.GetValue(StatType.Atk);
        double weaponTriangleBonus = weaponTriangle.GetWtbFromWeaponTriangle();
        int damage = (int)Math.Floor(attackValue * weaponTriangleBonus) - defensiveStat;
        return Math.Max(damage, 0);
    }

    private int GetDefensiveStat()
    {
        return _attackingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon) == "Magic"
            ? _defensiveUnit.CombatStats.GetValue(StatType.Res)
            : _defensiveUnit.CombatStats.GetValue(StatType.Def);
    }
}