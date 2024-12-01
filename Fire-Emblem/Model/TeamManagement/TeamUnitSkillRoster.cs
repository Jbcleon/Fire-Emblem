using Fire_Emblem.GameData;
using Fire_Emblem.Model.GameData;
using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Model.TeamManagement;

public class TeamUnitSkillRoster
{
    private readonly List<UnitSkillBundle> _teamUnitSKillRoster = new List<UnitSkillBundle>();

    public void AddUnitSkillBundle(UnitSkillBundle unitSkillBundle)
    {
        _teamUnitSKillRoster.Add(unitSkillBundle);
    }

    public Units CreateUnits(int teamId)
    {
        Units units = new Units();
        Characters characters = CharacterDictionaryBuilder.GetCharacterDictionary();
        foreach (UnitSkillBundle unitNameAndSkills in _teamUnitSKillRoster)
        {
            string unitName = unitNameAndSkills.Name;
            Skills skills = unitNameAndSkills.Skills;
            CharacterDataDto unitInfo = characters.GetCharacter(unitName);
            Unit unit = UnitBuilder.CreateUnit(unitInfo, skills, teamId);
            units.AddUnit(unit);
        }

        return units;
    }
}