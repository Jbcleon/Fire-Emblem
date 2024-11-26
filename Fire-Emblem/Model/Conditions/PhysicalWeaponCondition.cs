using Fire_Emblem.Enums;
using Fire_Emblem.Model;

namespace Fire_Emblem.Conditions;

public class PhysicalWeaponCondition : ICondition
{
    private readonly Unit _unit;

    public PhysicalWeaponCondition(Unit unit)
    {
        _unit = unit;
    }

    public bool IsMet()
    {
        string unitWeapon = _unit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);
        WeaponType weaponType = (WeaponType)Enum.Parse(typeof(WeaponType), unitWeapon);
        return weaponType != WeaponType.Magic;
    }
}