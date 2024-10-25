namespace Fire_Emblem.Exceptions;

public class InvalidTeamException : GameException
{
    public InvalidTeamException() : base("Archivo de equipos no válido")
    {
    }
}