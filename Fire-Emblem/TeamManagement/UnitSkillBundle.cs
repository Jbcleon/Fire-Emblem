namespace Fire_Emblem.TeamManagement;

public class UnitSkillBundle
{
    public readonly string Name;
    public readonly List<string> Skills;

    public UnitSkillBundle(string name, List<string> skills)
    {
        Name = name;
        Skills = skills;
    }
}