namespace Fire_Emblem.CombatManagement.RoundManagement;

public class SkillApplier
{
    private readonly List<Unit> _units;

    public SkillApplier(Unit firstUnit, Unit secondUnit)
    {
        _units = new List<Unit> {firstUnit, secondUnit };
    }

    public void Apply()
    {
        foreach (Unit unit in _units)
        {
            foreach (string skillName in unit.SkillsNames.GetHashSet())
            {
                Skill? skill = SkillBuilder.CreateSkill(skillName, unit);
                if (skill != null)
                {
                    skill.Apply();
                }
            }
        }
    }
}