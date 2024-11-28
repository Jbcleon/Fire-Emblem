using Fire_Emblem.Conditions;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Model.Conditions;

public class AllyWeaponCondition : ICondition
{
    private Unit _unit;
    private WeaponType _weaponType;

    public AllyWeaponCondition(Unit unit, WeaponType weaponType )
    {
        _weaponType = weaponType;
        _unit = unit;
    }


    public bool IsMet()
    {
        Unit[] allies = _unit.Allies;
        foreach (Unit unit in allies)
        {
            WeaponType unitWeapon =
                (WeaponType)Enum.Parse(typeof(WeaponType), unit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon));

            if (unitWeapon == _weaponType)
            {
                return true;
            }
        }

        return false;
    }
}