using Fire_Emblem.CombatManagement.SkillAppliers;

namespace Fire_Emblem.CombatManagement.RoundManagement;

public class RoundBuilder
{
    public Round Create(int roundNumber, Unit startingUnit, Unit counteringUnit)
    {

        Appliers primaryEffectsAppliers = new Appliers();
        primaryEffectsAppliers.AddApplier(new PrimaryEffectApplier(startingUnit, counteringUnit));
        primaryEffectsAppliers.AddApplier(new NeutralizerEffectApplier(startingUnit, counteringUnit));

        Appliers damageEffectsAppliers = new Appliers();
        damageEffectsAppliers.AddApplier(new DamageEffectApplier(startingUnit, counteringUnit));

        AdvantageReporter advantageReporter = new AdvantageReporter(startingUnit, counteringUnit);
        RoundInitializer roundInitializer = new RoundInitializer(startingUnit, counteringUnit, roundNumber, advantageReporter);
        FollowUpProcessor followUpProcessor = new FollowUpProcessor(startingUnit, counteringUnit);
        RoundExecutor roundExecutor = new RoundExecutor(startingUnit, counteringUnit, followUpProcessor);
        RoundEffectManager roundEffectManager = new RoundEffectManager(startingUnit, counteringUnit);

        return new Round(startingUnit, counteringUnit, primaryEffectsAppliers, damageEffectsAppliers, roundInitializer, roundExecutor, roundEffectManager);
    }
}
