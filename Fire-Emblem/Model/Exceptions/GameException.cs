namespace Fire_Emblem.Exceptions;

public class GameException : Exception
{
    protected GameException(string message) : base(message)
    {
    }
}