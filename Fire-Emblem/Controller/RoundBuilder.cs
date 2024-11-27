using Fire_Emblem.Model;

namespace Fire_Emblem.Controller;

public class RoundBuilder
{
    public Round Create(int roundNumber, Unit startingUnit, Unit counteringUnit)
    {
        AdvantageController advantageController = new AdvantageController(startingUnit, counteringUnit);
        DamageBeforeCombatController damageBeforeCombatController =
            new DamageBeforeCombatController(startingUnit, counteringUnit);
        RoundInitializer roundInitializer =
            new RoundInitializer(startingUnit, counteringUnit, roundNumber, advantageController);
        FollowUpController followUpController = new FollowUpController(startingUnit, counteringUnit);
        RoundExecutor roundExecutor = new RoundExecutor(startingUnit, counteringUnit, followUpController);
        RoundEffectController roundEffectController = new RoundEffectController(startingUnit, counteringUnit);

        return new Round(startingUnit, counteringUnit, roundInitializer,
            roundExecutor, roundEffectController, damageBeforeCombatController);
    }
}