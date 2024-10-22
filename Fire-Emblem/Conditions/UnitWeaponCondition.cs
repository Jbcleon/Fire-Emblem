using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class UnitWeaponCondition : ICondition
{
    private readonly Unit _unit;
    private readonly WeaponType _weapon;

    public UnitWeaponCondition(Unit unit, WeaponType weapon)
    {
        _unit = unit;
        _weapon = weapon;
    }

    public bool Evaluate()
    {
        WeaponType unitWeapon =
            (WeaponType)Enum.Parse(typeof(WeaponType), _unit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon));
        return unitWeapon == _weapon;
    }
}