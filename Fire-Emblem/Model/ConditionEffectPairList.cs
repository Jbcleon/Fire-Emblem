using Fire_Emblem.Enums;
using Fire_Emblem.Model.Enums;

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
        foreach (ConditionEffectPair pair in _conditionEffectPairs.AsEnumerable().Reverse())
        {
            if (pair.GetEffectPriority() == priority)
            {
                pair.Apply();
            }
        }
    }
}