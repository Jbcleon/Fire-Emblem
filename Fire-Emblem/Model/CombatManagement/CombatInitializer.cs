using Fire_Emblem.TeamManagement;

namespace Fire_Emblem.Model.CombatManagement;

public class CombatInitializer
{
    private readonly Team _firsTeam;
    private readonly Team _secondTeam;

    public CombatInitializer(Team firsTeam, Team secondTea)
    {
        _firsTeam = firsTeam;
        _secondTeam = secondTea;
    }

    public void InitializeTeamsCombatStats()
    {
        _firsTeam.Units.InitializeCombatStats();
        _secondTeam.Units.InitializeCombatStats();
    }

    public void ApplyBaseStatSkillsTeams()
    {
        _firsTeam.Units.ApplyBaseStatSkills();
        _secondTeam.Units.ApplyBaseStatSkills();
    }
}