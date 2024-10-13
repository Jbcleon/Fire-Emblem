namespace Fire_Emblem.TeamManagement;

public class TeamsCompositionBuilder
{
    private readonly string[] _infoTeams;

    public TeamsCompositionBuilder(string[] infoTeams)
    {
        _infoTeams = infoTeams;
    }

public Dictionary<int, List<UnitNameAndSkills>> GetCompositionTeamFrom()
    {
        Dictionary<int, List<UnitNameAndSkills>> teamsComposition = new Dictionary<int, List<UnitNameAndSkills>>();
        int numberOfPlayer = 0;
        foreach (string line in _infoTeams)
        {
            if (line.StartsWith("Player"))
            {
                numberOfPlayer++;
                teamsComposition[numberOfPlayer] = new List<UnitNameAndSkills>();
            }
            else
            {
                string[] infoUnit = line.Split(new[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                string nameUnit = infoUnit[0].Trim();
                List<string> skills = infoUnit.Length > 1
                    ? infoUnit[1].Split(',').Select(skill => skill.Trim()).ToList()
                    : new List<string>();
                UnitNameAndSkills unitNameAndSkills = new UnitNameAndSkills(nameUnit, skills);
                teamsComposition[numberOfPlayer].Add(unitNameAndSkills);
            }
        }

        return teamsComposition;
    }
}