namespace Fire_Emblem.TeamManagement;

public class Team
{
    public readonly Units Units;
    public readonly int PlayerId;

    public Team(Units units, int playerId)
    {
        Units = units;
        PlayerId = playerId;
    }
}