namespace Fire_Emblem;

public class FilePathsOrganizer
{

    private string _teamsFolder;

    public FilePathsOrganizer(string teamsFolder)
    {
        _teamsFolder = teamsFolder;
    }


    public string[] GetSortedTeamsFilesPaths()
    {
        string[] teamsFiles = Directory.GetFiles(_teamsFolder);
        return teamsFiles.OrderBy(fileName => fileName).ToArray();
    }
}