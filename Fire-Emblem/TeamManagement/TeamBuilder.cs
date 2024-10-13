using Fire_Emblem.GameData;

namespace Fire_Emblem.TeamManagement;

public static class TeamBuilder
{
    public static Team CreateTeamFrom(TeamUnitSkillRoster teamUnitSkillRoster, int teamId)
    {
        Dictionary<string, CharacterDataDto> characters = CharacterDictionaryBuilder.GetCharacterDictionary();
        List<Unit> unitsList = new List<Unit>();
        foreach (UnitSkillBundle unitNameAndSkills in teamUnitSkillRoster.GetHashSet())
        {
            string unitName = unitNameAndSkills.Name;
            Skills skills = unitNameAndSkills.Skills;
            CharacterDataDto unitInfo = characters[unitName];
            Unit unit = UnitBuilder.CreateUnit(unitInfo, skills, teamId);
            unitsList.Add(unit);
        }

        Team team = new Team(unitsList, teamId);
        return team;
    }
}