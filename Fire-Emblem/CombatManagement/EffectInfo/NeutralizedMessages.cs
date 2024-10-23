namespace Fire_Emblem.CombatManagement.EffectInfo;

public class NeutralizedMessages
{
    private List<string> _messages = new List<string>();

    public void AddMessage(string message)
    {
        _messages.Add(message);
    }

    public void AddLogs(EffectLogs effectLogs)
    {
        foreach (string log in _messages)
        {
            effectLogs.AddLog(log);
        }
    }
}