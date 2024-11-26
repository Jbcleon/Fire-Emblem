using Fire_Emblem.CombatManagement;
using Fire_Emblem.Model.CombatManagement;

namespace Fire_Emblem.EffectInfo;

public class NeutralizedLogs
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