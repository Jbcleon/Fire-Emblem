namespace Fire_Emblem.TeamManagement;

public class TeamInfoReader
{

    private readonly string[] _teamsPaths;

    public TeamInfoReader(string[] teamsPaths)
    {
        _teamsPaths = teamsPaths;
    }


    public string[] GetTeamsInfo(int numFile)
    {
        string[] infoTeams = File.ReadAllLines(_teamsPaths[numFile]);
        return infoTeams;
    }
}