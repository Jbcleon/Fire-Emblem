namespace Fire_Emblem.Model.CombatManagement;

public class EffectLogs
{
    private readonly List<string> _effectLogs = new List<string>();

    public void AddLog(string log)
    {
        _effectLogs.Add(log);
    }

    public IEnumerable<string> GetLogs()
    {
        return _effectLogs;
    }
}