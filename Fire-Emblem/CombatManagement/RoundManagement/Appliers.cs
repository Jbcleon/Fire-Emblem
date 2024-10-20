using Fire_Emblem.CombatManagement.SkillAppliers;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class Appliers
{
    private List<SkillApplier> _appliers = new List<SkillApplier>();

    public void AddApplier(SkillApplier applier)
    {
        _appliers.Add(applier);
    }

    public void  Apply()
    {
        foreach (SkillApplier applier in _appliers)
        {
            applier.Apply();
        }
    }
}