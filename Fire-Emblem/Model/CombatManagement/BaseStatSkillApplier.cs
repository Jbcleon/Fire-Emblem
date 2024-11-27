using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;
using Fire_Emblem.Model;
using Fire_Emblem.Model.Enums;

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
        foreach (string skillName in baseStatModifyingSkills)
        {
            if (skillName == BaseStatModifyingSkills.HpPlus15)
            {
                AlterStatBaseEffect baseEffect = new AlterStatBaseEffect(_unit, 15, new StatType[] { StatType.HP },
                    priority: Priority.Primary);
                baseEffect.Apply();
                _unit.SkillsNames.RemoveSkill(BaseStatModifyingSkills.HpPlus15);
            }
            else
            {
                throw new InvalidSkillNameException();
            }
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