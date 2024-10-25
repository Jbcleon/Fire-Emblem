namespace Fire_Emblem.Processors;

public interface IAttackEffectProcessor : IEffectProcessor
{
    int GetAdjustedDamageByEffects(Unit attackingUnit, Unit counteringUnit, int damage);
}