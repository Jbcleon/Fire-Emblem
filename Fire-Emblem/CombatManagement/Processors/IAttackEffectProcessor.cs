namespace Fire_Emblem.CombatManagement.Processors;

public interface IAttackEffectProcessor : IEffectProcessor
{
    int GetAdjustedDamageByEffects(Unit attackingUnit, Unit counteringUnit, int damage);
}