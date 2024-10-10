namespace Fire_Emblem;

public static class FilePathsOrganizer
{
    public static string[] GetSortedTeamsFilesPaths(string teamsFolder)
    {
        string[] teamsFiles = Directory.GetFiles(teamsFolder);
        return teamsFiles.OrderBy(fileName => fileName).ToArray();
    }
}