namespace Fire_Emblem.TeamManagement;

public class UnitNameAndSkills
{
    public readonly string Name;
    public readonly List<string> Skills;

    public UnitNameAndSkills(string name, List<string> skills)
    {
        Name = name;
        Skills = skills;
    }
}