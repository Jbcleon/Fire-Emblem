namespace Fire_Emblem.GameData;

using System.Text.Json;

public static class CharacterDictionaryBuilder
{
    public static Dictionary<string, CharacterDataDto> GetCharacterDictionary()
    {
        var characters = JsonSerializer.Deserialize<List<CharacterDataDto>>(File.ReadAllText("characters.json"))!;
        Dictionary<string, CharacterDataDto> charactersDictionary = new Dictionary<string, CharacterDataDto>();
        foreach (var character in characters!)
        {
            charactersDictionary[character.Name] = character;
        }

        return charactersDictionary;
    }
}