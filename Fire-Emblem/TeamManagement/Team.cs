namespace Fire_Emblem.TeamManagement;

public class Team
{
    public readonly int PlayerId;
    public readonly Units Units;

    public Team(Units units, int playerId)
    {
        Units = units;
        PlayerId = playerId;
    }
}