using Fire_Emblem.GameData;

namespace Fire_Emblem.TeamManagement;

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
        Dictionary<string, CharacterDataDto> characters = CharacterDictionaryBuilder.GetCharacterDictionary();
        foreach (UnitSkillBundle unitNameAndSkills in _teamUnitSKillRoster)
        {
            string unitName = unitNameAndSkills.Name;
            Skills skills = unitNameAndSkills.Skills;
            CharacterDataDto unitInfo = characters[unitName];
            Unit unit = UnitBuilder.CreateUnit(unitInfo, skills, teamId);
            units.AddUnit(unit);
        }

        return units;
    }
}