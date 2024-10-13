using Fire_Emblem.Enums;

namespace Fire_Emblem;

public class Units
{
    private readonly List<Unit> _units = new List<Unit>();

    public void AddUnit(Unit unit)
    {
        _units.Add(unit);
    }

    public int GetCount()
    {
        return _units.Count;
    }

    public IReadOnlyList<Unit> GetUnits()
    {
        return _units.AsReadOnly();
    }

    public Unit GetUnit(int index)
    {
        return _units[index];
    }

    public void RemoveUnitsWithZeroHp()
    {
        _units.RemoveAll(unit => unit.CombatStats.GetValue(StatType.HP) == 0);
    }

    public bool AnyUnitAlive()
    {
        return _units.Any(unit => unit.CombatStats.GetValue(StatType.HP) > 0);
    }
}