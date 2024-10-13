namespace Fire_Emblem.TeamManagement;

public class TeamsCompositionBuilder
{
    private readonly string[] _infoTeams;

    public TeamsCompositionBuilder(string[] infoTeams)
    {
        _infoTeams = infoTeams;
    }

public Dictionary<int, List<UnitSkillBundle>> GetCompositionTeamFrom()
    {
        Dictionary<int, List<UnitSkillBundle>> teamsComposition = new Dictionary<int, List<UnitSkillBundle>>();
        int numberOfPlayer = 0;
        foreach (string line in _infoTeams)
        {
            if (line.StartsWith("Player"))
            {
                numberOfPlayer++;
                teamsComposition[numberOfPlayer] = new List<UnitSkillBundle>();
            }
            else
            {
                string[] infoUnit = line.Split(new[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                string nameUnit = infoUnit[0].Trim();

                Skills skills = GetSkills(infoUnit);

                UnitSkillBundle unitSkillBundle = new UnitSkillBundle(nameUnit, skills);

                teamsComposition[numberOfPlayer].Add(unitSkillBundle);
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