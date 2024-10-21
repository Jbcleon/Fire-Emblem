namespace Fire_Emblem;

public class ConditionEffectPairList
{
    private readonly List<ConditionEffectPair> _conditionEffectPairs = new List<ConditionEffectPair>();

    public void AddConditionEffectPair(ConditionEffectPair pair)
    {
        _conditionEffectPairs.Add(pair);
    }

    public void ApplyAll()
    {
        foreach (ConditionEffectPair pair in _conditionEffectPairs)
        {
            pair.Apply();
        }
    }
}
