namespace Fire_Emblem.CombatManagement;

public static class BaseStatSkillApplier
{
    public static void ApplyBaseStatModifyingSkills(Unit unit)
    {
        List<string> baseStatModifyingSkills = GetBaseStatModifyingSkills(unit.SkillsNames);
        foreach (string skillName in baseStatModifyingSkills)
        {
            Skill? skill = null;
            if (skillName == BaseStatModifyingSkills.HpPlus15)
            {
                skill = SkillBuilder.CreateSkill(BaseStatModifyingSkills.HpPlus15, unit);
                unit.SkillsNames.RemoveSkill(BaseStatModifyingSkills.HpPlus15);
            }

            skill?.Apply();
        }
    }


    private static List<string> GetBaseStatModifyingSkills(Skills skillsNames)
    {
        List<string> baseStatModifyingSkills = new List<string>();

        if (skillsNames.ContainsSkill(BaseStatModifyingSkills.HpPlus15))
        {
            baseStatModifyingSkills.Add(BaseStatModifyingSkills.HpPlus15);
        }

        return baseStatModifyingSkills;
    }
}