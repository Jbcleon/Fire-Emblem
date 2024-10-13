namespace Fire_Emblem;

public class Skills
{
    private readonly List<string> _skills = new List<string>();

    public void AddSkill(string skillName)
    {
        _skills.Add(skillName);
    }

    public int GetCount()
    {
        return _skills.Count;
    }

    public IReadOnlyList<string> GetSkills()
    {
        return _skills.AsReadOnly();
    }

    public void RemoveSkill(string skillName)
    {
        _skills.Remove(skillName);
    }

    public bool ContainsSkill(string skillName)
    {
        return _skills.Contains(skillName);
    }
}