using Fire_Emblem_View;

namespace Fire_Emblem.Views;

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