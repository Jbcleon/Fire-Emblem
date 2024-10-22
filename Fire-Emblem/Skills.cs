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


    public void RemoveSkill(string skillName)
    {
        _skills.Remove(skillName);
    }

    public bool ContainsSkill(string skillName)
    {
        return _skills.Contains(skillName);
    }

    public HashSet<string> GetSkillsSet()
    {
        return new HashSet<string>(_skills);
    }


    public void ApplyPrimaryEffectsOfSkills(Unit unit)
    {
        SkillBuilder skillBuilder = new SkillBuilder(unit);
        foreach (string skillName in _skills)
        {
            Skill skill = skillBuilder.CreateSkill(skillName);
            skill.ApplyPrimaryEffects();
        }
    }

    public void ApplyDamageEffectsOfSkills(Unit unit)
    {
        SkillBuilder skillBuilder = new SkillBuilder(unit);
        foreach (string skillName in _skills)
        {
            Skill skill = skillBuilder.CreateSkill(skillName);
            skill.ApplyDamageEffects();
        }
    }

    public void ApplyFinallyDamageEffectsOfSkills(Unit unit)
    {
        SkillBuilder skillBuilder = new SkillBuilder(unit);
        foreach (string skillName in _skills)
        {
            Skill skill = skillBuilder.CreateSkill(skillName);
            skill.ApplyFinallyDamageEffects();
        }
    }
}