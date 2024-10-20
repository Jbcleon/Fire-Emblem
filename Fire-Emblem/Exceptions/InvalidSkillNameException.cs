namespace Fire_Emblem.Exceptions;

public class InvalidSkillNameException : GameException
{
    public InvalidSkillNameException() : base("Nombre de skill inválido")
    {
    }
}