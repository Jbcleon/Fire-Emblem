namespace Fire_Emblem.TeamManagement;

public static class TeamInfoReader
{
    public static string[] GetTeamsInfo(string[] teamsPaths, int numFile)
    {
        string[] infoTeams = File.ReadAllLines(teamsPaths[numFile]);
        return infoTeams;
    }
}