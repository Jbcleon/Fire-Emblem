using Fire_Emblem_View;
using Fire_Emblem.Model;

namespace Fire_Emblem.Views;

public static class SkillsManagerView
{
    private static View _view;

    public static void AssignView(View view)
    {
        _view = view;
    }


    public static void ShowEffectLogsBeforeCombat(Unit unit)
    {
        foreach (string log in unit.EffectLogsBeforeCombat.GetLogs())
        {
            _view.WriteLine($"{log}");
        }
    }
}