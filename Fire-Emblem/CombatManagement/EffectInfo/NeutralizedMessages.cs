namespace Fire_Emblem.CombatManagement.EffectInfo;

public class NeutralizedMessages
{
    private List<string> _messages = new List<string>();

    public void AddMessage(string message)
    {
        _messages.Add(message);
    }

    public IReadOnlyList<string> GetMessages()
    {
        return _messages.AsReadOnly();
    }
}