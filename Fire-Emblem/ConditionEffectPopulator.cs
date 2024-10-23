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

public class ConditionEffectPopulator
{
    private readonly Unit _unit;

    public ConditionEffectPopulator(Unit unit)
    {
        _unit = unit;
    }

    public void BuildEffectConditionPairs(string skillName,  ConditionEffectPairList conditionEffectPairs)
    {
        if (skillName == "Fair Fight")
        {
            int atkBonus = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusForUnit = new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk },
                priority: Priority.Primary);
            Effect bonusForRival =  new BonusEffect(_unit.ActualRival, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusForUnit));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusForRival));
        }
        else if (skillName == "Will to Win")
        {
            const int bonus = 8;
            const int percent = 50;
            ICondition hpCondition = new HpBelowPercentCondition(_unit, percent);
            Effect bonusForUnit  = new BonusEffect(_unit, bonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, bonusForUnit));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            ICondition mostRecentOpponentCondition = new MostRecentOpponentCondition(_unit);
            Effect bonusForUnit = new BonusEffect(_unit, change, new List<StatType> { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(mostRecentOpponentCondition, bonusForUnit));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(_unit.BaseStats.GetValue(StatType.Atk) * 0.5);
            ICondition condition = new TrueCondition();
            Effect bonusFirsAttack = new BonusEffectForAttack(_unit, change, new List<StatType> { StatType.Atk },
                AttackType.FirstAttack, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition , bonusFirsAttack));
        }
        else if (skillName == "Perceptive")
        {
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect perceptiveEffect =  new PerceptiveEffect(_unit, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, perceptiveEffect));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Magic);
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Wrath")
        {
            ICondition condition = new TrueCondition();
            Effect wrathEffect = new WrathEffect(_unit, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, wrathEffect));
        }
        else if (skillName == "Resolve")
        {
            int percent = 75;
            const int change = 7;
            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit),
                new UnitWeaponCondition(_unit, WeaponType.Sword)
            });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Death Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
        }
        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName.StartsWith("Brazen"))
        {
            const int change = 10;
            const int percent = 80;
            List<StatType> statTypes = new List<StatType>();
            if (skillName == "Brazen Atk/Spd")
            {
                statTypes.Add(StatType.Atk);
                statTypes.Add(StatType.Spd);
            }
            else if (skillName == "Brazen Atk/Def")
            {
                statTypes.Add(StatType.Atk);
                statTypes.Add(StatType.Def);
            }
            else if (skillName == "Brazen Atk/Res")
            {
                statTypes.Add(StatType.Atk);
                statTypes.Add(StatType.Res);
            }
            else if (skillName == "Brazen Spd/Def")
            {
                statTypes.Add(StatType.Spd);
                statTypes.Add(StatType.Def);
            }
            else if (skillName == "Brazen Spd/Res")
            {
                statTypes.Add(StatType.Spd);
                statTypes.Add(StatType.Res);
            }
            else if (skillName == "Brazen Def/Res")
            {
                statTypes.Add(StatType.Def);
                statTypes.Add(StatType.Res);
            }
            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, statTypes, priority: Priority.Primary)));
        }
        else if (skillName.EndsWith("Boost"))
        {
            const int change = 6;
            const int advantage = 3;
            List<StatType> statTypes = new List<StatType>();
            if (skillName == "Fire Boost")
            {
                statTypes.Add(StatType.Atk);
            }
            else if (skillName == "Wind Boost")
            {
                statTypes.Add(StatType.Spd);
            }
            else if (skillName == "Earth Boost")
            {
                statTypes.Add(StatType.Def);
            }
            else if (skillName == "Water Boost")
            {
                statTypes.Add(StatType.Res);
            }

            ICondition condition = new HpAdvantageCondition(_unit, _unit.ActualRival, advantage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, statTypes, priority: Priority.Primary)));
        }
        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new ChaosStyleCondition(_unit, _unit.ActualRival),
                new UnitStartCombatCondition(_unit)
            });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            ICondition condition = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
        }
        else if (skillName == "Charmer")
        {
            const int change = 3;
            ICondition condition = new MostRecentOpponentCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change,new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Luna")
        {
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new LunaEffect(_unit.ActualRival, priority: Priority.Primary)));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;
            ICondition condition = new OrCondition(new List<ICondition>
                { new UnitStartCombatCondition(_unit.ActualRival), new HpFullCondition(_unit.ActualRival) });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Beorc's Blessing")
        {
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Agnea's Arrow")
        {
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Soulblade")
        {
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Sword);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new SoulbladeEffect(_unit.ActualRival, priority: Priority.Primary)));
        }
        else if (skillName == "Sandstorm")
        {
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SandstormEffect(_unit, priority: Priority.Primary)));
        }
        else if (skillName.EndsWith("Agility"))
        {
            const int spdChange = 12;
            const int atkPenalty = 6;
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Agility")
                weaponType = WeaponType.Sword;
            else if (skillName == "Lance Agility")
                weaponType = WeaponType.Lance;
            else if (skillName == "Bow Agility")
                weaponType = WeaponType.Bow;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit, atkPenalty, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
        }
        else if (skillName.EndsWith("Power"))
        {
            const int atkChange = 10;
            const int defPenalty = 10;
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Power")
                weaponType = WeaponType.Sword;
            else if (skillName == "Lance Power")
                weaponType = WeaponType.Lance;
            else if (skillName == "Axe Power")
                weaponType = WeaponType.Axe;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit, defPenalty, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName.EndsWith("Focus"))
        {
            const int atkChange = 10;
            const int resPenalty = 10;
            WeaponType weaponType = WeaponType.Sword;
            if (skillName == "Sword Focus")
                weaponType = WeaponType.Sword;
            else if (skillName == "Bow Focus")
                weaponType = WeaponType.Bow;
            ICondition condition = new UnitWeaponCondition(_unit, weaponType);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new PenaltyEffect(_unit, resPenalty, new List<StatType> { StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Close Def")
        {
            const int change = 8;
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
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Distant Def")
        {
            const int change = 8;
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new OrCondition(new List<ICondition>
                {
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
                })
            });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }

        else if (skillName == "Lull Atk/Spd")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
        }
        else if (skillName == "Lull Atk/Def")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(),new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary) ));
        }
        else if (skillName == "Lull Atk/Res")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(),new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary )));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));

        }
        else if (skillName == "Lull Spd/Def")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Lull Spd/Res")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Lull Def/Res")
        {
            int change = 3;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }

        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
        }
        else if (skillName == "Dragonskin")
        {
            const int change = 6;
            ICondition condition = new OrCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpAbovePercentCondition(_unit.ActualRival, 75)
            });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }
        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, penaltyChange, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizePenaltyEffect(_unit, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit.ActualRival, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }, priority: Priority.Primary)));
        }


        else if (skillName == "Dragon Wall")
        {
            ICondition damageCondition = new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res, StatType.Res);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, new PercentStatDifferenceEffect(_unit, StatType.Res, priority: Priority.Secondary)));
        }
        else if (skillName == "Dodge")
        {
            ICondition damageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary)));
        }
        else if (skillName == "Golden Lotus")
        {
            const double percentReduction = 0.5;
            ICondition damageCondition = new PhysicalWeaponCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, new SpecificPercentReductionForAttackEffect(_unit, percentReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }
        else if (skillName == "Gentility")
        {
            const int value = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary)));
        }
        else if (skillName.EndsWith("Guard"))
        {
            const int value = 5;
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
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary)));
        }
        else if (skillName == "Arms Shield")
        {
            const int value = 7;
            ICondition condition = new AdvantageCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary)));
        }

        else if (skillName == "Sympathetic")
        {
            const int value = 5;
            ICondition condition = new AndCondition(new List<ICondition>
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpBelowPercentCondition(_unit, 50)
            });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary)));
        }
        else if (skillName == "Back at You")
        {
            ICondition damageCondition = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition, new HalfLostHpDamageEffect(_unit, priority: Priority.Secondary)));
        }
        else if (skillName == "Lunar Brace")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition physicalWeapon = new PhysicalWeaponCondition(_unit);
            ICondition andCondition = new AndCondition(new List<ICondition> { unitStart, physicalWeapon });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, new LunarBraceEffect(_unit, priority: Priority.Secondary)));
        }
        else if (skillName == "Bravery")
        {
            const int value = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificExtraDamageEffect(_unit, value, priority: Priority.Secondary)));
        }
        else if (skillName == "Bushido")
        {
            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificExtraDamageEffect(_unit, 7, priority: Priority.Secondary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(spdAdvantageCondition, new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary)));
        }
        else if (skillName == "Moon-Twin Wing")
        {
            const int atkSpdPenalty = 5;
            const int percentHp = 25;

            ICondition hpCondition = new HpAbovePercentCondition(_unit, percentHp);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, new PenaltyEffect(_unit.ActualRival, atkSpdPenalty, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));

            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            ICondition andCondition = new AndCondition(new List<ICondition> { hpCondition, spdAdvantageCondition });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary)));
        }
        else if (skillName == "Blue Skies")
        {
            const int extraDamage = 5;
            const int damageReduction = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary)));
        }
        else if (skillName == "Aegis Shield")
        {
            const int defBonus = 6;
            const int resBonus = 3;

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary)));

            const double firstAttackDamageReduction = 0.5;

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }
        else if (skillName == "Remote Sparrow")
        {
            const int atkSpdBonus = 7;
            const double firstAttackDamageReduction = 0.3;

            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, atkSpdBonus, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }
        else if (skillName == "Remote Mirror")
        {
            const int atkBonus = 7;
            const int resBonus = 10;
            const double firstAttackDamageReduction = 0.3;
            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }
        else if (skillName == "Remote Sturdy")
        {
            const int atkBonus = 7;
            const int defBonus = 10;
            const double firstAttackDamageReduction = 0.3;

            ICondition condition = new UnitStartCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, atkBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }

        else if (skillName == "Fierce Stance")
        {
            const int aktBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, aktBonus, new List<StatType> { StatType.Atk }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Darting Stance")
        {
            const int spdBonus = 8;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, spdBonus, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Steady Stance")
        {
            const int defBonus = 8;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, defBonus, new List<StatType> { StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Warding Stance")
        {
            const int resBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, resBonus, new List<StatType> { StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Kestrel Stance")
        {
            const int atkSpdBonus = 6;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, atkSpdBonus, new List<StatType> { StatType.Atk, StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Sturdy Stance")
        {
            const int atkDefBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, atkDefBonus, new List<StatType> { StatType.Atk, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Mirror Stance")
        {
            const int atkResBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, atkResBonus, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Steady Posture")
        {
            const int spdDefBonus = 6;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, spdDefBonus, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Swift Stance")
        {
            const int spdResBonus = 6;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, spdResBonus, new List<StatType> { StatType.Spd, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Bracing Stance")
        {
            const int defResBonus = 6;
            const double followUpDamageReduction = 0.1;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new BonusEffect(_unit, defResBonus, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction, AttackType.FollowUp, priority: Priority.Secondary)));
        }
        else if (skillName == "Poetic Justice")
        {
            const int spdPenalty = 4;
            const double extraDamagePercent = 0.15;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, spdPenalty, new List<StatType> { StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PercentOfRivalStatDamageEffect(_unit, StatType.Atk, extraDamagePercent, priority: Priority.Secondary)));
        }
        else if (skillName == "Laguz Friend")
        {
            const double percentReduction = 0.5;
            const double statPenaltyPercentage = 0.5;


            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new NeutralizeBonusEffect(_unit, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new StatReductionEffect(_unit, statPenaltyPercentage, new List<StatType> { StatType.Def, StatType.Res }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificPercentReductionAllAttacks(_unit, percentReduction, priority: Priority.Secondary)));
        }

        else if (skillName == "Chivalry")
        {
            const int extraDamage = 2;
            const int damageReduction = 2;
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalHpCondition = new HpFullCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new List<ICondition> { unitStart, rivalHpCondition });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary)));
        }

        else if (skillName == "Dragon's Wrath")
        {
            const double firstAttackDamageReduction = 0.25;
            const double extraDamagePercentage = 0.25;

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new SpecificPercentReductionForAttackEffect(_unit, firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary)));

            ICondition atkGreaterThanResCondition = new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Atk, StatType.Res);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(atkGreaterThanResCondition, new DragonsWrathEffect(_unit, StatType.Atk, StatType.Res, extraDamagePercentage, priority: Priority.Secondary)));
        }
        else if (skillName == "Prescience")
        {
            const int atkResPenalty = 5;
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, atkResPenalty, new List<StatType> { StatType.Atk, StatType.Res }, priority: Priority.Primary)));
            const double firstAttackReduction = 0.30;
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalUsesMagicOrBow = new OrCondition(new List<ICondition>
            {
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
            });
            ICondition combinedCondition = new OrCondition(new List<ICondition> { unitStart, rivalUsesMagicOrBow });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(combinedCondition,  new SpecificPercentReductionForAttackEffect(_unit, firstAttackReduction, AttackType.FirstAttack, priority: Priority.Secondary)));
        }
        else if (skillName == "Extra Chivalry")
        {
            const int change = 5;
            const int hpPercent = 50;
            ICondition hpCondition = new HpAbovePercentCondition(_unit.ActualRival, hpPercent);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new HpPercentDamageReductionEffect(_unit, priority: Priority.Secondary)));
        }
        else if (skillName == "Guard Bearing")
        {
            const int penalty = 4;

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(), new PenaltyEffect(_unit.ActualRival, penalty, new List<StatType> { StatType.Spd, StatType.Def }, priority: Priority.Primary)));

            ICondition firstCombatCondition = new FirstCombatCondition(_unit);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(firstCombatCondition, new SpecificPercentReductionAllAttacks(_unit, 0.6, priority: Priority.Secondary)));
            ICondition notCondition = new NegationCondition(firstCombatCondition);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(notCondition, new SpecificPercentReductionAllAttacks(_unit, 0.3, priority: Priority.Secondary)));
        }
        else if (skillName == "Divine Recreation")
        {
            ICondition hpRivalCondition = new HpAbovePercentCondition(_unit.ActualRival, 50);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, new PenaltyEffect(_unit.ActualRival, 4, new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }, priority: Priority.Primary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, new SpecificPercentReductionForAttackEffect(_unit, 0.3, AttackType.FirstAttack, priority: Priority.Secondary)));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, new DivineRecreationEffect(_unit, priority: Priority.Tertiary)));
        }
        else
        {
            throw new InvalidSkillNameException();
        }
    }
}