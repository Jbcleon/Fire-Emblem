using Fire_Emblem.Model.TeamManagement;

namespace Fire_Emblem.TeamManagement;

public class TeamsCompositionBuilder
{
    private readonly string[] _infoTeams;

    public TeamsCompositionBuilder(string[] infoTeams)
    {
        _infoTeams = infoTeams;
    }

    public TeamsComposition GetCompositionTeamFrom()
    {
        TeamsComposition teamsComposition = new TeamsComposition();
        int numberOfPlayer = 0;
        foreach (string line in _infoTeams)
        {
            if (line.StartsWith("Player"))
            {
                numberOfPlayer++;
                teamsComposition.AddTeamUnitSkillRoster(numberOfPlayer, new TeamUnitSkillRoster());
            }
            else
            {
                string[] infoUnit = line.Split(new[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                string nameUnit = infoUnit[0].Trim();

                Skills skills = GetSkills(infoUnit);

                UnitSkillBundle unitSkillBundle = new UnitSkillBundle(nameUnit, skills);

                teamsComposition.AddUnitSkillBundle(numberOfPlayer, unitSkillBundle);
            }
        }

        return teamsComposition;
    }

    private Skills GetSkills(string[] infoUnit)
    {
        Skills skills = new Skills();
        if (infoUnit.Length > 1)
        {
            List<string> skillNames = infoUnit[1]
                .Split(',')
                .Select(skill => skill.Trim())
                .ToList();

            foreach (string skillName in skillNames)
            {
                skills.AddSkill(skillName);
            }
        }

        return skills;
    }
}