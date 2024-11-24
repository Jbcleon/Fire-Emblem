using Fire_Emblem.GameData;

namespace Fire_Emblem.Model.GameData;

public class Characters
{
    private Dictionary<string, CharacterDataDto> _charactersDictionary = new Dictionary<string, CharacterDataDto>();

    public void AddCharacter(string name, CharacterDataDto characterDataDto)
    {
        _charactersDictionary[name] = characterDataDto;
    }


    public CharacterDataDto GetCharacter(string name)
    {
        return _charactersDictionary[name];
    }
}