using Fire_Emblem_View;

namespace Fire_Emblem.Views;

public static class SkillsManagerView
{
    private static View _view;

    public static void AssignView(View view)
    {
        _view = view;
    }


    public static void ShowEffectLogs(Unit unit)
    {
        foreach (string log in unit.EffectLogs.GetLogs())
        {
            _view.WriteLine($"{log}");
        }
    }

}