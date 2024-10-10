namespace Fire_Emblem.GameData;

using System.Text.Json;

public static class SkillDictionaryBuilder
{
    public static Dictionary<string, SkillDataDto> GetSkillDictionary()
    {
        var skills = JsonSerializer.Deserialize<List<SkillDataDto>>(File.ReadAllText("skills.json"));
        Dictionary<string, SkillDataDto> skillsDictionary = new Dictionary<string, SkillDataDto>();
        foreach (var skill in skills!)
        {
            skillsDictionary[skill.Name] = skill;
        }

        return skillsDictionary;
    }
}