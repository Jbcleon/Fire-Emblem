using Fire_Emblem.Processors;

namespace Fire_Emblem.Model.Processors;

public interface IAttackEffectProcessor : IEffectProcessor
{
    int GetAdjustedDamageByEffects(Unit attackingUnit, Unit counteringUnit, int damage);
}