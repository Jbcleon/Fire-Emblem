using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Effects.Neutralizers;
using Fire_Emblem.Enums;

namespace Fire_Emblem;

public static class SkillBuilder
{
    public static Skill? CreateSkill(string skillName, Unit unit)
    {
        List<Effect> effects = new List<Effect>();
        List<ICondition> conditions = new List<ICondition>();

        //Bonus

        if (skillName == "HP +15")
        {
            int change = 15;
            conditions.Add(new TrueCondition());
            effects.Add(new AlterStatBaseEffect(unit, change, new List<StatType> { StatType.HP }));
        }
        else if (skillName == "Fair Fight")
        {
            int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
            effects.Add(new BonusEffect(unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Will to Win")
        {
            const int change = 8;
            const int percent = 50;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            conditions.Add(new MostRecentOpponentCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(unit.BaseStats[StatType.Atk] * 0.5);
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffectForAttack(unit, change, new List<StatType> { StatType.Atk },
                AttackType.FirstAttack));
        }
        else if (skillName == "Perceptive")
        {
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new PerceptiveEffect(unit));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Magic));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Wrath")
        {
            conditions.Add(new TrueCondition());
            effects.Add(new WrathEffect(unit));
        }
        else if (skillName == "Resolve")
        {
            int percent = 75;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            const int change = 7;
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            conditions.Add(new TrueCondition());
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            conditions.Add(new UnitStartCombatCondition(unit));
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Sword));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Death Blow")
        {
            const int change = 8;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Brazen Atk/Spd")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Brazen Atk/Def")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Brazen Atk/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Brazen Spd/Def")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Brazen Spd/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Brazen Def/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.Add(new HpBelowPercentCondition(unit, percent));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Fire Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.Add(new HpAdvantageCondition(unit, unit.ActualRival, advantage));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Wind Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.Add(new HpAdvantageCondition(unit, unit.ActualRival, advantage));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Earth Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.Add(new HpAdvantageCondition(unit, unit.ActualRival, advantage));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Water Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.Add(new HpAdvantageCondition(unit, unit.ActualRival, advantage));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            ICondition chaosStyleCondition = new ChaosStyleCondition(unit, unit.ActualRival);
            ICondition unitStartCombat = new UnitStartCombatCondition(unit);
            conditions.Add(new AndCondition(new List<ICondition> { chaosStyleCondition, unitStartCombat }));
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Spd }));
        }

        //Penalties

        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            conditions.Add(new UnitStartCombatCondition(unit));
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            conditions.Add(new UnitStartCombatCondition(unit.ActualRival));
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            conditions.Add(new GenderCondition(unit.ActualRival, GenderType.Male));
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            conditions.Add(new GenderCondition(unit.ActualRival, GenderType.Male));
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Charmer")
        {
            const int change = 3;
            conditions.Add(new MostRecentOpponentCondition(unit));
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Luna")
        {
            conditions.Add(new TrueCondition());
            effects.Add(new LunaEffect(unit.ActualRival));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(unit.ActualRival);
            ICondition rivalHpFull = new HpFullCondition(unit.ActualRival);
            ICondition condition = new OrCondition(rivalStartsCombat, rivalHpFull);
            conditions.Add(condition);
            effects.Add(new PenaltyEffect(unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }

        //Neutralizers

        else if (skillName == "Beorc's Blessing")
        {
            conditions.Add(new TrueCondition());
            effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Agnea's Arrow")
        {
            conditions.Add(new TrueCondition());
            effects.Add(new NeutralizePenaltyEffect(unit,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Soulblade")
        {
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Sword));
            effects.Add(new SoulbladeEffect(unit.ActualRival));
        }
        else if (skillName == "Sandstorm")
        {
            conditions.Add(new TrueCondition());
            effects.Add(new SandstormEffect(unit));
        }
        else if (skillName == "Sword Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Sword));
            effects.Add(new BonusEffect(unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.Add(new PenaltyEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Lance Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Lance));
            effects.Add(new BonusEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.Add(new PenaltyEffect(unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Sword Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Sword));
            effects.Add(new BonusEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.Add(new PenaltyEffect(unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Bow));
            effects.Add(new BonusEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.Add(new PenaltyEffect(unit, resChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Lance Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Lance));
            effects.Add(new BonusEffect(unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.Add(new PenaltyEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Axe Power")
        {
            const int atkChange = 10;
            const int defChange = 10;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Axe));
            effects.Add(new BonusEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.Add(new PenaltyEffect(unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Bow));
            effects.Add(new BonusEffect(unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.Add(new PenaltyEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Sword Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            conditions.Add(new UnitWeaponCondition(unit, WeaponType.Sword));
            effects.Add(new BonusEffect(unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.Add(new PenaltyEffect(unit, resChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Close Def")
        {
            const int change = 8;
            ICondition rivalStartsCombat = new UnitStartCombatCondition(unit.ActualRival);
            ICondition rivalUsesSword = new UnitWeaponCondition(unit.ActualRival, WeaponType.Sword);
            ICondition rivalUsesLance = new UnitWeaponCondition(unit.ActualRival, WeaponType.Lance);
            ICondition rivalUsesAxe = new UnitWeaponCondition(unit.ActualRival, WeaponType.Axe);
            ICondition rivalUsesMeleeWeapon =
                new OrCondition(rivalUsesSword, new OrCondition(rivalUsesLance, rivalUsesAxe));
            ICondition closeDefCondition =
                new AndCondition(new List<ICondition> { rivalStartsCombat, rivalUsesMeleeWeapon });
            conditions.Add(closeDefCondition);
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Distant Def")
        {
            const int change = 8;
            ICondition rivalStartsCombat = new UnitStartCombatCondition(unit.ActualRival);
            ICondition rivalUsesMagic = new UnitWeaponCondition(unit.ActualRival, WeaponType.Magic);
            ICondition rivalUsesBow = new UnitWeaponCondition(unit.ActualRival, WeaponType.Bow);
            ICondition rivalUseWeapon = new OrCondition(rivalUsesMagic, rivalUsesBow);
            ICondition distantDefCondition =
                new AndCondition(new List<ICondition> { rivalStartsCombat, rivalUseWeapon });
            conditions.Add(distantDefCondition);
            effects.Add(new BonusEffect(unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName.StartsWith("Lull"))
        {
            int change = 3;
            conditions.Add(new TrueCondition());

            if (skillName == "Lull Atk/Spd")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
            }
            else if (skillName == "Lull Atk/Def")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Def }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Def }));
            }
            else if (skillName == "Lull Atk/Res")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Res }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Res }));
            }
            else if (skillName == "Lull Spd/Def")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Def }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Def }));
            }
            else if (skillName == "Lull Spd/Res")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Res }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Res }));
            }
            else if (skillName == "Lull Def/Res")
            {
                effects.Add(new PenaltyEffect(unit.ActualRival, change,
                    new List<StatType> { StatType.Def, StatType.Res }));
                effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                    new List<StatType> { StatType.Def, StatType.Res }));
            }
        }
        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            conditions.Add(new TrueCondition());

            effects.Add(new BonusEffect(unit, bonusChange, new List<StatType> { StatType.Def, StatType.Res }));
            effects.Add(new PenaltyEffect(unit, penaltyChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.Add(new TrueCondition());

            effects.Add(new BonusEffect(unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Spd }));
            effects.Add(new PenaltyEffect(unit, penaltyChange, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.Add(new TrueCondition());

            effects.Add(new BonusEffect(unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Def }));
            effects.Add(new PenaltyEffect(unit, penaltyChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.Add(new TrueCondition());

            effects.Add(new BonusEffect(unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Res }));
            effects.Add(new PenaltyEffect(unit, penaltyChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Dragonskin")
        {
            int change = 6;
            int percent = 75;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(unit.ActualRival);
            ICondition rivalHasHighHp = new HpAbovePercentCondition(unit.ActualRival, percent);
            conditions.Add(new OrCondition(rivalStartsCombat, rivalHasHighHp));

            effects.Add(new BonusEffect(unit, change,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }
        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            conditions.Add(new TrueCondition());

            effects.Add(new PenaltyEffect(unit.ActualRival, penaltyChange,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.Add(new NeutralizePenaltyEffect(unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.Add(new NeutralizeBonusEffect(unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }

        return new Skill(effects, conditions);
    }
}