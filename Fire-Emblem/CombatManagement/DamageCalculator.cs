using Fire_Emblem.Enums;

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
        int damage = (int)Math.Floor(_attackingUnit.CombatStats.GetValue(StatType.Atk) *
                                     weaponTriangle.GetWtbFromWeaponTriangle()) -
                     defensiveStat;
        return Math.Max(damage, 0);
    }

    private int GetDefensiveStat()
    {
        return _attackingUnit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon) == "Magic"
            ? _defensiveUnit.CombatStats.GetValue(StatType.Res)
            : _defensiveUnit.CombatStats.GetValue(StatType.Def);
    }
}