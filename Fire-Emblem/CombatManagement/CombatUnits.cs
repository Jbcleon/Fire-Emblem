namespace Fire_Emblem.CombatManagement;

public class CombatUnits
{
    private List<Unit> _combatUnits = new List<Unit>();

    public void AddUnits(IEnumerable<Unit> units)
    {
        foreach (Unit unit in units)
        {
            _combatUnits.Add(unit);
        }
    }

    public IReadOnlyList<Unit> GetUnits()
    {
        return _combatUnits.AsReadOnly();
    }
}