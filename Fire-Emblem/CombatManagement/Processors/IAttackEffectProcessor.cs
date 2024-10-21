namespace Fire_Emblem.CombatManagement.Processors;

public interface IAttackEffectProcessor : IEffectProcessor
{
    int GetAdjustedDamageByEffects(int damage);
}