namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundBuilder
{
    public Round Create(int roundNumber, Unit startingUnit, Unit counteringUnit)
    {
        var skillApplier = new SkillApplier(startingUnit, counteringUnit);
        var roundInitializer = new RoundInitializer(startingUnit, counteringUnit, roundNumber);
        var roundExecutor = new RoundExecutor(startingUnit, counteringUnit);
        var roundEffectManager = new RoundEffectManager(startingUnit, counteringUnit);

        return new Round(startingUnit, counteringUnit, skillApplier, roundInitializer, roundExecutor, roundEffectManager);
    }
}
