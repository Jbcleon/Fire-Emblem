using System.Text.Json;
using Fire_Emblem.GameData;

namespace Fire_Emblem.Model.GameData;

public static class CharacterDictionaryBuilder
{
    public static Characters GetCharacterDictionary()
    {
        var characters = JsonSerializer.Deserialize<List<CharacterDataDto>>(File.ReadAllText("characters.json"))!;
        Characters charactersDictionary = new Characters();
        foreach (var character in characters!)
        {
            charactersDictionary.AddCharacter(character.Name, character);
        }

        return charactersDictionary;
    }
}