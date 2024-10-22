using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Effects.Damage;
using Fire_Emblem.Effects.Damage.AbsoluteDamageReduction;
using Fire_Emblem.Effects.Damage.ExtraDamage;
using Fire_Emblem.Effects.Damage.PercentDamageReduction;
using Fire_Emblem.Effects.Neutralizers;
using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;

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
        ConditionEffectPairList primaryConditionEffectPairs = new ConditionEffectPairList();
        ConditionEffectPairList damageConditionEffectPairs = new ConditionEffectPairList();
        ConditionEffectPairList finallyDamageConditionEffectPairs = new ConditionEffectPairList();
        EffectCollection effects = new EffectCollection();

        if (skillName == "HP +15")
        {
            int change = 15;
            effects.AddEffect(new AlterStatBaseEffect(_unit, change, new List<StatType> { StatType.HP }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Fair Fight")
        {
            int atkBonus = 6;
            effects.AddEffect(new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            effects.AddEffect(new BonusEffect(_unit.ActualRival, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Will to Win")
        {
            const int bonus = 8;
            const int percent = 50;
            effects.AddEffect(new BonusEffect(_unit, bonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new MostRecentOpponentCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(_unit.BaseStats.GetValue(StatType.Atk) * 0.5);
            effects.AddEffect(new BonusEffectForAttack(_unit, change, new List<StatType> { StatType.Atk },
                AttackType.FirstAttack, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Perceptive")
        {
            effects.AddEffect(new PerceptiveEffect(_unit, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Magic);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Wrath")
        {
            effects.AddEffect(new WrathEffect(_unit, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Resolve")
        {
            int percent = 75;
            const int change = 7;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit),
                new UnitWeaponCondition(_unit, WeaponType.Sword)
            });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Death Blow")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName.StartsWith("Brazen"))
        {
            const int change = 10;
            const int percent = 80;
            if (skillName == "Brazen Atk/Spd")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            }
            else if (skillName == "Brazen Atk/Def")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            }
            else if (skillName == "Brazen Atk/Res")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            }
            else if (skillName == "Brazen Spd/Def")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary));
            }
            else if (skillName == "Brazen Spd/Res")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
            }
            else if (skillName == "Brazen Def/Res")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            }

            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName.EndsWith("Boost"))
        {
            const int change = 6;
            const int advantage = 3;
            if (skillName == "Fire Boost")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            }
            else if (skillName == "Wind Boost")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            }
            else if (skillName == "Earth Boost")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            }
            else if (skillName == "Water Boost")
            {
                effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            }

            ICondition condition = new HpAdvantageCondition(_unit, _unit.ActualRival, advantage);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new ChaosStyleCondition(_unit, _unit.ActualRival),
                new UnitStartCombatCondition(_unit)
            });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Charmer")
        {
            const int change = 3;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new MostRecentOpponentCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Luna")
        {
            effects.AddEffect(new LunaEffect(_unit.ActualRival, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            ICondition condition = new OrCondition(new List<ICondition>
                { new UnitStartCombatCondition(_unit.ActualRival), new HpFullCondition(_unit.ActualRival) });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Beorc's Blessing")
        {
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Agnea's Arrow")
        {
            effects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Soulblade")
        {
            effects.AddEffect(new SoulbladeEffect(_unit.ActualRival, priority: Priority.Primary));
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Sword);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Sandstorm")
        {
            effects.AddEffect(new SandstormEffect(_unit, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName.EndsWith("Agility"))
        {
            const int spdChange = 12;
            const int atkPenalty = 6;
            effects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, atkPenalty, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Agility")
                weaponType = WeaponType.Sword;
            else if (skillName == "Lance Agility")
                weaponType = WeaponType.Lance;
            else if (skillName == "Bow Agility")
                weaponType = WeaponType.Bow;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName.EndsWith("Power"))
        {
            const int atkChange = 10;
            const int defPenalty = 10;
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, defPenalty, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Power")
                weaponType = WeaponType.Sword;
            else if (skillName == "Lance Power")
                weaponType = WeaponType.Lance;
            else if (skillName == "Axe Power")
                weaponType = WeaponType.Axe;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName.EndsWith("Focus"))
        {
            const int atkChange = 10;
            const int resPenalty = 10;
            effects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, resPenalty, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Focus")
                weaponType = WeaponType.Sword;
            else if (skillName == "Bow Focus")
                weaponType = WeaponType.Bow;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Close Def")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new OrCondition(new List<ICondition>
                {
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe)
                })
            });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Distant Def")
        {
            const int change = 8;
            effects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new OrCondition(new List<ICondition>
                {
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
                })
            });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName.StartsWith("Lull"))
        {
            int change = 3;
            if (skillName == "Lull Atk/Spd")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            }
            else if (skillName == "Lull Atk/Def")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            }
            else if (skillName == "Lull Atk/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            }
            else if (skillName == "Lull Spd/Def")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary));
            }
            else if (skillName == "Lull Spd/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
            }
            else if (skillName == "Lull Def/Res")
            {
                effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
                effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            }

            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            effects.AddEffect(
                new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            effects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Dragonskin")
        {
            const int change = 6;
            effects.AddEffect(new BonusEffect(_unit, change,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition condition = new OrCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpAbovePercentCondition(_unit.ActualRival, 75)
            });
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, penaltyChange,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            effects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }


        else if (skillName == "Dragon Wall")
        {
            effects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Res, priority: Priority.Secondary));
            ICondition damageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res, StatType.Res);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, effects));
        }
        else if (skillName == "Dodge")
        {
            effects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary));
            ICondition damageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, effects));
        }
        else if (skillName == "Golden Lotus")
        {
            const double percentReduction = 0.5;
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, percentReduction, AttackType.FirstAttack, priority: Priority.Secondary));
            ICondition damageCondition = new PhysicalWeaponCondition(_unit.ActualRival);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, effects));
        }
        else if (skillName == "Gentility")
        {
            const int value = 5;
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName.EndsWith("Guard"))
        {
            const int value = 5;
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary));
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Bow Guard")
                weaponType = WeaponType.Bow;
            else if (skillName == "Axe Guard")
                weaponType = WeaponType.Axe;
            else if (skillName == "Magic Guard")
                weaponType = WeaponType.Magic;
            else if (skillName == "Lance Guard")
                weaponType = WeaponType.Lance;
            ICondition damageCondition = new UnitWeaponCondition(_unit.ActualRival, weaponType);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, effects));
        }
        else if (skillName == "Arms Shield")
        {
            const int value = 7;
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary));
            ICondition condition = new AdvantageCondition(_unit);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }

        else if (skillName == "Sympathetic")
        {
            const int value = 5;
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary));
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpBelowPercentCondition(_unit, 50)
            });
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Back at You")
        {
            effects.AddEffect(new HalfLostHpDamageEffect(_unit, priority: Priority.Secondary));
            ICondition damageCondition = new UnitStartCombatCondition(_unit.ActualRival);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, effects));
        }
        else if (skillName == "Lunar Brace")
        {
            effects.AddEffect(new LunarBraceEffect(_unit, priority: Priority.Secondary));
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition physicalWeapon = new PhysicalWeaponCondition(_unit);
            ICondition andCondition = new AndCondition(new List<ICondition> { unitStart, physicalWeapon });
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, effects));
        }
        else if (skillName == "Bravery")
        {
            const int value = 5;
            effects.AddEffect(new SpecificExtraDamageEffect(_unit, value, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Bushido")
        {
            effects.AddEffect(new SpecificExtraDamageEffect(_unit, 7, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
            effects = new EffectCollection();
            effects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary));
            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(spdAdvantageCondition, effects));
        }
        else if (skillName == "Moon-Twin Wing")
        {
            const int atkSpdPenalty = 5;
            const int percentHp = 25;

            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, atkSpdPenalty,
                new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition hpCondition = new HpAbovePercentCondition(_unit, percentHp);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, effects));

            effects = new EffectCollection();
            effects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary));
            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            ICondition andCondition = new AndCondition(new List<ICondition> { hpCondition, spdAdvantageCondition });
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, effects));
        }
        else if (skillName == "Blue Skies")
        {
            const int extraDamage = 5;
            const int damageReduction = 5;
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary));
            effects.AddEffect(new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Aegis Shield")
        {
            const int defBonus = 6;
            const int resBonus = 3;

            effects.AddEffect(new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            effects.AddEffect(new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary));

            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));

            const double firstAttackDamageReduction = 0.5;
            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction,
                AttackType.FirstAttack, priority: Priority.Secondary));

            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Remote Sparrow")
        {
            const int atkSpdBonus = 7;
            const double firstAttackDamageReduction = 0.3;

            effects.AddEffect(new BonusEffect(_unit, atkSpdBonus, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));


            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction,
                AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Remote Mirror")
        {
            const int atkBonus = 7;
            const int resBonus = 10;
            const double firstAttackDamageReduction = 0.3;

            effects.AddEffect(new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            effects.AddEffect(new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));

            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction,
                AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }
        else if (skillName == "Remote Sturdy")
        {
            const int atkBonus = 7;
            const int defBonus = 10;
            const double firstAttackDamageReduction = 0.3;

            effects.AddEffect(new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            effects.AddEffect(new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            ICondition condition = new UnitStartCombatCondition(_unit);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));


            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction,
                AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, effects));
        }

        else if (skillName == "Fierce Stance")
        {
            const int aktBonus = 8;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, aktBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Darting Stance")
        {
            const int spdBonus = 8;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, spdBonus, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Steady Stance")
        {
            const int defBonus = 8;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Warding Stance")
        {
            const int resBonus = 8;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Kestrel Stance")
        {
            const int atkSpdBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, atkSpdBonus, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Sturdy Stance")
        {
            const int atkDefBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, atkDefBonus, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Mirror Stance")
        {
            const int atkResBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, atkResBonus, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Steady Posture")
        {
            const int spdDefBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, spdDefBonus, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary));

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Swift Stance")
        {
            const int spdResBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, spdResBonus, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Bracing Stance")
        {
            const int defResBonus = 6;
            const double followUpDamageReduction = 0.1;

            effects.AddEffect(new BonusEffect(_unit, defResBonus, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));

            effects = new EffectCollection();
            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, effects));
        }
        else if (skillName == "Poetic Justice")
        {
            const int spdPenalty = 4;
            const double extraDamagePercent = 0.15;

            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, spdPenalty, new List<StatType> { StatType.Spd }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));

            effects = new EffectCollection();
            effects.AddEffect(new PercentOfRivalStatDamageEffect(_unit, StatType.Atk, extraDamagePercent, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Laguz Friend")
        {
            const double percentReduction = 0.5;
            const double statPenaltyPercentage = 0.5;


            effects.AddEffect(new NeutralizeBonusEffect(_unit, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));


            effects = new EffectCollection();
            effects.AddEffect(new StatReductionEffect(_unit, statPenaltyPercentage,
                new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary));
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));


            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionAllAttacks(_unit, percentReduction, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }

        else if (skillName == "Chivalry")
        {
            const int extraDamage = 2;
            const int damageReduction = 2;
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalHpCondition = new HpFullCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new List<ICondition> { unitStart, rivalHpCondition });

            effects.AddEffect(new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary));
            effects.AddEffect(new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, effects));
        }

        else if (skillName == "Dragon's Wrath")
        {
            const double firstAttackDamageReduction = 0.25;
            const double extraDamagePercentage = 0.25;


            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction,
                AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));

            effects = new EffectCollection();

            ICondition atkGreaterThanResCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Atk, StatType.Res);

            effects.AddEffect(new DragonsWrathEffect(_unit, StatType.Atk, StatType.Res, extraDamagePercentage, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(atkGreaterThanResCondition,
                effects));
        }
        else if (skillName == "Prescience")
        {
            const int atkResPenalty = 5;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, atkResPenalty,
                new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary));

            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));


            const double firstAttackReduction = 0.30;
            effects = new EffectCollection();


            ICondition unitStart = new UnitStartCombatCondition(_unit);

            ICondition rivalUsesMagicOrBow = new OrCondition(new List<ICondition>
            {
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
            });

            ICondition combinedCondition = new OrCondition(new List<ICondition> { unitStart, rivalUsesMagicOrBow });

            effects.AddEffect(
                new SpecificPercentReductionForAttackEffect(_unit, firstAttackReduction, AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(combinedCondition, effects));
        }
        else if (skillName == "Extra Chivalry")
        {
            const int change = 5;
            const int hpPercent = 50;

            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def }, priority: Priority.Primary));

            ICondition hpCondition = new HpAbovePercentCondition(_unit.ActualRival, hpPercent);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, effects));


            effects = new EffectCollection();
            effects.AddEffect(new HpPercentDamageReductionEffect(_unit, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));
        }
        else if (skillName == "Guard Bearing")
        {
            const int penalty = 4;
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, penalty,
                new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary))

        ;
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), effects));

            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionAllAttacks(_unit, 0.6, priority: Priority.Secondary));
            ICondition firstCombatCondition = new FirstCombatCondition(_unit);


            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(firstCombatCondition, effects));

            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionAllAttacks(_unit, 0.3, priority: Priority.Secondary));
            ICondition notCondition = new NegationCondition(firstCombatCondition);
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(notCondition, effects));
        }
        else if (skillName == "Divine Recreation")
        {
            effects.AddEffect(new PenaltyEffect(_unit.ActualRival, 4,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }, priority: Priority.Primary));
            ICondition hpRivalCondition = new HpAbovePercentCondition(_unit.ActualRival, 50);
            primaryConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, effects));

            effects = new EffectCollection();
            effects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit, 0.3, AttackType.FirstAttack, priority: Priority.Secondary));
            damageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, effects));

            effects = new EffectCollection();
            effects.AddEffect(new DivineRecreationEffect(_unit, priority: Priority.Tertiary));
            finallyDamageConditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, effects));
        }
        else
        {
            throw new InvalidSkillNameException();
        }

        return new Skill(primaryConditionEffectPairs, damageConditionEffectPairs, finallyDamageConditionEffectPairs);
    }
}