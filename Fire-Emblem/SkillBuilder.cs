using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Effects.Neutralizers;
using Fire_Emblem.Enums;

namespace Fire_Emblem;

public class SkillBuilder
{
    private readonly Unit _unit;

    public SkillBuilder(Unit unit)
    {
        _unit = unit;
    }

    public Skill CreateSkill(string skillName)
    {
        EffectCollection effects = new EffectCollection();
        ConditionCollection conditions = new ConditionCollection();


        if (skillName == "HP +15")
        {
            int change = 15;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new AlterStatBaseEffect(_unit, change, new List<StatType> { StatType.HP }));
        }
        else if (skillName == "Fair Fight")
        {
            int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new BonusEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Will to Win")
        {
            const int change = 8;
            const int percent = 50;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            conditions.AddCondition(new MostRecentOpponentCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(_unit.BaseStats.GetValue(StatType.Atk) * 0.5);
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffectForAttack(_unit, change, new List<StatType> { StatType.Atk },
                AttackType.FirstAttack));
        }
        else if (skillName == "Perceptive")
        {
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new PerceptiveEffect(_unit));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Magic));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Wrath")
        {
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new WrathEffect(_unit));
        }
        else if (skillName == "Resolve")
        {
            int percent = 75;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            const int change = 7;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Death Blow")
        {
            const int change = 8;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Brazen Atk/Spd")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Brazen Atk/Def")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Brazen Atk/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Brazen Spd/Def")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Brazen Spd/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Brazen Def/Res")
        {
            const int change = 10;
            const int percent = 80;
            conditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Fire Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Wind Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Earth Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Water Boost")
        {
            const int change = 6;
            const int advantage = 3;
            conditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            ICondition chaosStyleCondition = new ChaosStyleCondition(_unit, _unit.ActualRival);
            ICondition unitStartCombat = new UnitStartCombatCondition(_unit);
            conditions.AddCondition(new AndCondition(new List<ICondition> { chaosStyleCondition, unitStartCombat }));
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }


        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            conditions.AddCondition(new UnitStartCombatCondition(_unit));
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            conditions.AddCondition(new UnitStartCombatCondition(_unit.ActualRival));
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            conditions.AddCondition(new GenderCondition(_unit.ActualRival, GenderType.Male));
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            conditions.AddCondition(new GenderCondition(_unit.ActualRival, GenderType.Male));
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Charmer")
        {
            const int change = 3;
            conditions.AddCondition(new MostRecentOpponentCondition(_unit));
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Luna")
        {
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new LunaEffect(_unit.ActualRival));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalHpFull = new HpFullCondition(_unit.ActualRival);
            ICondition condition = new OrCondition(new List<ICondition> { rivalStartsCombat, rivalHpFull });
            conditions.AddCondition(condition);
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Def }));
        }


        else if (skillName == "Beorc's Blessing")
        {
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Agnea's Arrow")
        {
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Soulblade")
        {
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            effects.AddEffect(new SoulbladeEffect(_unit.ActualRival));
        }
        else if (skillName == "Sandstorm")
        {
            conditions.AddCondition(new TrueCondition());
            effects.AddEffect(new SandstormEffect(_unit));
        }
        else if (skillName == "Sword Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            effects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Lance Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Lance));
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Sword Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Bow));
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new PenaltyEffect(_unit, resChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Lance Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Lance));
            effects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Axe Power")
        {
            const int atkChange = 10;
            const int defChange = 10;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Axe));
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Bow));
            effects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            effects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Sword Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            conditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            effects.AddEffect(new PenaltyEffect(_unit, resChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Close Def")
        {
            const int change = 8;
            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalUsesMeleeWeapon = new OrCondition(new List<ICondition>
            {
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe)
            });

            ICondition closeDefCondition =
                new AndCondition(new List<ICondition> { rivalStartsCombat, rivalUsesMeleeWeapon });
            conditions.AddCondition(closeDefCondition);

            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Distant Def")
        {
            const int change = 8;
            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalUseWeapon = new OrCondition(new List<ICondition>
            {
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
            });

            ICondition distantDefCondition =
                new AndCondition(new List<ICondition> { rivalStartsCombat, rivalUseWeapon });
            conditions.AddCondition(distantDefCondition);

            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName.StartsWith("Lull"))
        {
            int change = 3;
            conditions.AddCondition(new TrueCondition());

            if (skillName == "Lull Atk/Spd")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
            }
            else if (skillName == "Lull Atk/Def")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Def }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Def }));
            }
            else if (skillName == "Lull Atk/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Res }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Res }));
            }
            else if (skillName == "Lull Spd/Def")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Def }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Def }));
            }
            else if (skillName == "Lull Spd/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Res }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Res }));
            }
            else if (skillName == "Lull Def/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Def, StatType.Res }));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Def, StatType.Res }));
            }
        }
        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            conditions.AddCondition(new TrueCondition());

            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Def, StatType.Res }));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.AddCondition(new TrueCondition());

            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Spd }));
            effects.AddEffect(
                new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.AddCondition(new TrueCondition());

            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Def }));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditions.AddCondition(new TrueCondition());

            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Res }));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Dragonskin")
        {
            int change = 6;
            int percent = 75;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalHasHighHp = new HpAbovePercentCondition(_unit.ActualRival, percent);
            ICondition dragonskinCondition =
                new OrCondition(new List<ICondition> { rivalStartsCombat, rivalHasHighHp });

            conditions.AddCondition(dragonskinCondition);

            effects.AddEffect(new BonusEffect(_unit, change,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }
        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            conditions.AddCondition(new TrueCondition());

            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, penaltyChange,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }

        return new Skill(effects, conditions);
    }
}