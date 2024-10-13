namespace Fire_Emblem.TeamManagement;

public class TeamUnitSkillRoster
{
    private List<UnitSkillBundle> _teamUnitSKillRoster = new List<UnitSkillBundle>();

    public void AddUnitSkillBundle(UnitSkillBundle unitSkillBundle)
    {
        _teamUnitSKillRoster.Add(unitSkillBundle);
    }

    public HashSet<UnitSkillBundle> GetHashSet()
    {
        return _teamUnitSKillRoster.ToHashSet();
    }
}