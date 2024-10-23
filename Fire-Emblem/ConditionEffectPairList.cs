using Fire_Emblem.Enums;

namespace Fire_Emblem;

public class ConditionEffectPairList
{
    private readonly List<ConditionEffectPair> _conditionEffectPairs = new List<ConditionEffectPair>();

    public void AddConditionEffectPair(ConditionEffectPair pair)
    {
        _conditionEffectPairs.Add(pair);
    }

    public void ApplyEffectsByPriority(Priority priority)
    {
        for (int i = _conditionEffectPairs.Count - 1; i >= 0; i--)
        {
            ConditionEffectPair pair = _conditionEffectPairs[i];
            Priority effectPriority = pair.GetEffectPriority();
            if (effectPriority == priority)
            {
                pair.Apply();
            }
        }
    }
}