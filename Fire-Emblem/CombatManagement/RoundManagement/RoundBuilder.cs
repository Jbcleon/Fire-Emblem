namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundBuilder
{
    public Round Create(int roundNumber, Unit startingUnit, Unit counteringUnit)
    {
        SkillApplier skillApplier = new SkillApplier(startingUnit, counteringUnit);
        RoundInitializer roundInitializer = new RoundInitializer(startingUnit, counteringUnit, roundNumber);
        FollowUpProcessor followUpProcessor = new FollowUpProcessor(startingUnit, counteringUnit);
        RoundExecutor roundExecutor = new RoundExecutor(startingUnit, counteringUnit, followUpProcessor);
        RoundEffectManager roundEffectManager = new RoundEffectManager(startingUnit, counteringUnit);

        return new Round(startingUnit, counteringUnit, skillApplier, roundInitializer, roundExecutor, roundEffectManager);
    }
}
