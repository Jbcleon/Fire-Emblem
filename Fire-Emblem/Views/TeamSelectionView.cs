using Fire_Emblem_View;

namespace Fire_Emblem.Views;

public static class TeamSelectionView
{
    private static View _view;

    public static void AssignView(View view)
    {
        TeamSelectionView._view = view;
    }

    public static int GetSelectedFile(string[] teamsPaths)
    {
        _view.WriteLine("Elige un archivo para cargar los equipos");
        for (int i = 0; i < teamsPaths.Length; i++)
        {
            string fileName = Path.GetFileName(teamsPaths[i]);
            _view.WriteLine($"{i}: {fileName}");
        }

        int selectedFile = Convert.ToInt32(_view.ReadLine());
        return selectedFile;
    }

    public static void ShowInvalidTeamsMessage()
    {
        _view.WriteLine("Archivo de equipos no válido");
    }
}