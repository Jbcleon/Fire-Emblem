using Fire_Emblem_View;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class ViewAssigner
{
    public void Assign(View view)
    {
        TeamSelectionView.AssignView(view);
        RoundInfoView.AssignView(view);
        TeamCombatView.AssignView(view);
        SkillsManagerView.AssignView(view);
    }
}
