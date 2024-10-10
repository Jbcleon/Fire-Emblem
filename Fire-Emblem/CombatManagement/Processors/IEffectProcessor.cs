namespace Fire_Emblem.CombatManagement.Processors;

public interface IEffectProcessor
{
    void Apply();
    void Revert();
}