using Fire_Emblem.Enums;

namespace Fire_Emblem.Conditions;

public class ChaosStyleCondition : ICondition
{
    private readonly Unit _unit;
    private readonly Unit _rival;

    private readonly List<WeaponType> _physicalWeapons = new List<WeaponType>
    {
        WeaponType.Sword,
        WeaponType.Lance,
        WeaponType.Axe,
        WeaponType.Bow
    };

    public ChaosStyleCondition(Unit unit, Unit rival)
    {
        _unit = unit;
        _rival = rival;
    }

    public bool Evaluate()
    {
        return IsPhysicalVsMagic() || IsMagicVsPhysical();
    }

    private bool IsPhysicalVsMagic()
    {
        return IsPhysicalWeapon(GetWeaponType(_unit)) &&
               IsMagicWeapon(GetWeaponType(_rival));
    }

    private bool IsMagicVsPhysical()
    {
        return IsMagicWeapon(GetWeaponType(_unit)) &&
               IsPhysicalWeapon(GetWeaponType(_rival));
    }

    private bool IsPhysicalWeapon(WeaponType weaponType)
    {
        return _physicalWeapons.Contains(weaponType);
    }

    private bool IsMagicWeapon(WeaponType weaponType)
    {
        return weaponType == WeaponType.Magic;
    }


    private WeaponType GetWeaponType(Unit unit)
    {
        string weaponString = unit.UnitInfo.GetAttribute(UnitStringAtribute.Weapon);
        return Enum.Parse<WeaponType>(weaponString);
    }
}