namespace Fire_Emblem.TeamManagement;

public class Team
{
    public readonly List<Unit> UnitsList;
    public readonly int PlayerId;

    public Team(List<Unit> unitsList, int playerId)
    {
        UnitsList = unitsList;
        PlayerId = playerId;
    }
}