namespace Fire_Emblem.TeamManagement;

public class UnitSkillBundle
{
    public readonly string Name;
    public readonly Skills Skills;

    public UnitSkillBundle(string name, Skills skills)
    {
        Name = name;
        Skills = skills;
    }
}