using Fire_Emblem.Exceptions;

namespace Fire_Emblem.CombatManagement;

public class BaseStatSkillApplier
{
    private readonly Skills _skillsNames;
    private readonly Unit _unit;

    public BaseStatSkillApplier(Unit unit)
    {
        _unit = unit;
        _skillsNames = _unit.SkillsNames;
    }

    public void ApplyBaseStatModifyingSkills()
    {
        List<string> baseStatModifyingSkills = GetBaseStatModifyingSkills();
        SkillBuilder skillBuilder = new SkillBuilder(_unit);
        foreach (string skillName in baseStatModifyingSkills)
        {
            Skill skill;
            if (skillName == BaseStatModifyingSkills.HpPlus15)
            {
                skill = skillBuilder.CreateSkill(BaseStatModifyingSkills.HpPlus15);
                _unit.SkillsNames.RemoveSkill(BaseStatModifyingSkills.HpPlus15);
            }
            else
            {
                throw new InvalidSkillNameException();
            }

            skill.ApplyPrimaryEffects();
        }
    }


    private List<string> GetBaseStatModifyingSkills()
    {
        List<string> baseStatModifyingSkills = new List<string>();

        if (_skillsNames.ContainsSkill(BaseStatModifyingSkills.HpPlus15))
        {
            baseStatModifyingSkills.Add(BaseStatModifyingSkills.HpPlus15);
        }

        return baseStatModifyingSkills;
    }
}