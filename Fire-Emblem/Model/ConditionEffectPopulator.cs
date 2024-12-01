using Fire_Emblem.Conditions;
using Fire_Emblem.Effects.Alters;
using Fire_Emblem.Effects.Damage;
using Fire_Emblem.Effects.Neutralizers;
using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;
using Fire_Emblem.Model.Conditions;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Effects;
using Fire_Emblem.Model.Effects.Alters;
using Fire_Emblem.Model.Effects.Damage;
using Fire_Emblem.Model.Effects.Damage.AbsoluteDamageReduction;
using Fire_Emblem.Model.Effects.Damage.AfterCombat;
using Fire_Emblem.Model.Effects.Damage.BeforeCombat;
using Fire_Emblem.Model.Effects.Damage.ExtraDamage;
using Fire_Emblem.Model.Effects.Damage.PercentDamageReduction;
using Fire_Emblem.Model.Effects.GuaranteedfollowUp;
using Fire_Emblem.Model.Effects.Healings;
using Fire_Emblem.Model.Effects.NegationCounterAttack;
using Fire_Emblem.Model.Effects.NegationFollowUp;
using Fire_Emblem.Model.Effects.NeutralizeGuaranteedFollowUp;
using Fire_Emblem.Model.Effects.NeutralizeNegationCounterAttack;
using Fire_Emblem.Model.Effects.NeutralizeNegationFollowUp;
using Fire_Emblem.Model.Enums;
using Fire_Emblem.Views;

namespace Fire_Emblem.Model;

public class ConditionEffectPopulator
{
    private readonly Unit _unit;

    public ConditionEffectPopulator(Unit unit)
    {
        _unit = unit;
    }

    public void BuildEffectConditionPairs(string skillName, ConditionEffectPairList conditionEffectPairs)
    {
        if (skillName == "Mystic Boost")
        {
            ICondition trueCondition = new TrueCondition();
            int penaltyAmount = 5;
            Effect penaltyAtk =
                new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[] { StatType.Atk }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, penaltyAtk));

            int hpAmount = 10;
            Effect healingAfterCombat = new HealingAfterCombatEffect(_unit, Priority.Quinary, hpAmount);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, healingAfterCombat));
        }
        else if (skillName == "Fair Fight")
        {
            const int atkBonus = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusForUnit = new BonusEffect(_unit, atkBonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect bonusForRival = new BonusEffect(_unit.ActualRival, atkBonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusForUnit));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusForRival));
        }
        else if (skillName == "Will to Win")
        {
            const int bonus = 8;
            const int percent = 50;
            ICondition hpCondition = new HpBelowPercentCondition(_unit, percent);
            Effect bonusForUnit = new BonusEffect(_unit, bonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, bonusForUnit));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            ICondition mostRecentOpponentCondition = new MostRecentOpponentCondition(_unit);
            Effect bonusForUnit = new BonusEffect(_unit, change, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(mostRecentOpponentCondition,
                bonusForUnit));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(_unit.BaseStats.GetValue(StatType.Atk) * 0.5);
            ICondition condition = new TrueCondition();
            Effect bonusFirsAttack = new BonusEffectForAttack(_unit, change, new StatType[] { StatType.Atk },
                AttackType.FirstAttack, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusFirsAttack));
        }
        else if (skillName == "Perceptive")
        {
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect perceptiveEffect = new PerceptiveEffect(_unit, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, perceptiveEffect));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Magic);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def },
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
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            ICondition condition = new AndCondition(new ICondition[]
            {
                new UnitStartCombatCondition(_unit),
                new UnitWeaponCondition(_unit, WeaponType.Sword)
            });
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Death Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Atk, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd, StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName.StartsWith("Brazen"))
        {
            const int change = 10;
            const int percent = 80;
            StatType[] statTypes;
            if (skillName == "Brazen Atk/Spd")
            {
                statTypes = new StatType[] { StatType.Atk, StatType.Spd };
            }
            else if (skillName == "Brazen Atk/Def")
            {
                statTypes = new StatType[] { StatType.Atk, StatType.Def };
            }
            else if (skillName == "Brazen Atk/Res")
            {
                statTypes = new StatType[] { StatType.Atk, StatType.Res };
            }
            else if (skillName == "Brazen Spd/Def")
            {
                statTypes = new StatType[] { StatType.Spd, StatType.Def };
            }
            else if (skillName == "Brazen Spd/Res")
            {
                statTypes = new StatType[] { StatType.Spd, StatType.Res };
            }
            else if (skillName == "Brazen Def/Res")
            {
                statTypes = new StatType[] { StatType.Def, StatType.Res };
            }
            else
            {
                throw new InvalidSkillNameException();
            }

            ICondition condition = new HpBelowPercentCondition(_unit, percent);
            Effect bonusEffect = new BonusEffect(_unit, change, statTypes, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName.EndsWith("Boost"))
        {
            const int change = 6;
            const int advantage = 3;
            StatType[] statTypes;

            if (skillName == "Fire Boost")
            {
                statTypes = new StatType[] { StatType.Atk };
            }
            else if (skillName == "Wind Boost")
            {
                statTypes = new StatType[] { StatType.Spd };
            }
            else if (skillName == "Earth Boost")
            {
                statTypes = new StatType[] { StatType.Def };
            }
            else if (skillName == "Water Boost")
            {
                statTypes = new StatType[] { StatType.Res };
            }
            else
            {
                throw new InvalidSkillNameException();
            }

            ICondition condition = new HpAdvantageCondition(_unit, _unit.ActualRival, advantage);
            Effect bonusEffect = new BonusEffect(_unit, change, statTypes, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            ICondition condition = new AndCondition(new ICondition[]
            {
                new ChaosStyleCondition(_unit, _unit.ActualRival),
                new UnitStartCombatCondition(_unit)
            });
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
        }

        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            ICondition condition = new UnitStartCombatCondition(_unit.ActualRival);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            ICondition condition = new GenderCondition(_unit.ActualRival, GenderType.Male);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }

        else if (skillName == "Charmer")
        {
            const int change = 3;
            ICondition condition = new MostRecentOpponentCondition(_unit);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Spd }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Luna")
        {
            ICondition condition = new TrueCondition();
            Effect lunaEffect = new LunaEffect(_unit.ActualRival, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, lunaEffect));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;
            ICondition condition = new OrCondition(new ICondition[]
                { new UnitStartCombatCondition(_unit.ActualRival), new HpFullCondition(_unit.ActualRival) });
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Def }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Beorc's Blessing")
        {
            ICondition condition = new TrueCondition();
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Agnea's Arrow")
        {
            ICondition condition = new TrueCondition();
            Effect neutralizePenaltyEffect = new NeutralizePenaltyEffect(_unit,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizePenaltyEffect));
        }
        else if (skillName == "Soulblade")
        {
            ICondition condition = new UnitWeaponCondition(_unit, WeaponType.Sword);
            Effect soulbladeEffect = new SoulbladeEffect(_unit.ActualRival, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, soulbladeEffect));
        }

        else if (skillName == "Sandstorm")
        {
            ICondition condition = new TrueCondition();
            Effect sandstormEffect = new SandstormEffect(_unit, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, sandstormEffect));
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
            Effect bonusEffect = new BonusEffect(_unit, spdChange, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, atkPenalty, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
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
            Effect bonusEffect = new BonusEffect(_unit, atkChange, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, defPenalty, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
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
            Effect bonusEffect = new BonusEffect(_unit, atkChange, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, resPenalty, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Close Def")
        {
            const int change = 8;
            ICondition condition = new AndCondition(new ICondition[]
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new OrCondition(new ICondition[]
                {
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe)
                })
            });
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Distant Def")
        {
            const int change = 8;
            ICondition condition = new AndCondition(new ICondition[]
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new OrCondition(new ICondition[]
                {
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                    new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
                })
            });
            Effect bonusEffect = new BonusEffect(_unit, change, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Atk/Spd")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Spd }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Atk/Def")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Def }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Def }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Atk/Res")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Res }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Res }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Spd/Def")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Spd, StatType.Def }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Spd, StatType.Def }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Spd/Res")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Spd, StatType.Res }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Spd, StatType.Res }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Lull Def/Res")
        {
            int change = 3;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Def, StatType.Res }, priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Def, StatType.Res }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, bonusChange, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, penaltyChange, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, bonusChange, new StatType[] { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, penaltyChange,
                new StatType[] { StatType.Def, StatType.Res }, priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, bonusChange, new StatType[] { StatType.Atk, StatType.Def },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, penaltyChange, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            ICondition condition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, bonusChange, new StatType[] { StatType.Atk, StatType.Res },
                priority: Priority.Primary);
            Effect penaltyEffect = new PenaltyEffect(_unit, penaltyChange, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
        }
        else if (skillName == "Dragonskin")
        {
            const int change = 6;
            ICondition condition = new OrCondition(new ICondition[]
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpAbovePercentCondition(_unit.ActualRival, 75)
            });
            Effect bonusEffect = new BonusEffect(_unit, change,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }

        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, penaltyChange,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect neutralizePenaltyEffect = new NeutralizePenaltyEffect(_unit,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit.ActualRival,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res },
                priority: Priority.Primary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizePenaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
        }
        else if (skillName == "Dragon Wall")
        {
            ICondition damageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res, StatType.Res);
            Effect percentStatDifferenceEffect =
                new PercentStatDifferenceEffect(_unit, StatType.Res, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition,
                percentStatDifferenceEffect));
        }
        else if (skillName == "Dodge")
        {
            ICondition damageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            Effect percentStatDifferenceEffect =
                new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition,
                percentStatDifferenceEffect));
        }
        else if (skillName == "Golden Lotus")
        {
            const double percentReduction = 0.5;
            ICondition damageCondition = new PhysicalWeaponCondition(_unit.ActualRival);
            Effect specificPercentReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                percentReduction, AttackType.FirstAttack, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition,
                specificPercentReductionEffect));
        }
        else if (skillName == "Gentility")
        {
            const int value = 5;
            ICondition condition = new TrueCondition();
            Effect absoluteDamageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition,
                absoluteDamageReductionEffect));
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
            Effect absoluteDamageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(damageCondition,
                absoluteDamageReductionEffect));
        }

        else if (skillName == "Arms Shield")
        {
            const int value = 7;
            ICondition condition = new AdvantageCondition(_unit);
            Effect damageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }
        else if (skillName == "Sympathetic")
        {
            const int value = 5;
            ICondition condition = new AndCondition(new ICondition[]
            {
                new UnitStartCombatCondition(_unit.ActualRival),
                new HpBelowPercentCondition(_unit, 50)
            });
            Effect damageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, value, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }
        else if (skillName == "Back at You")
        {
            ICondition damageCondition = new UnitStartCombatCondition(_unit.ActualRival);
            Effect halfLostHpDamageEffect = new HalfLostHpDamageEffect(_unit, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(
                new ConditionEffectPair(damageCondition, halfLostHpDamageEffect));
        }
        else if (skillName == "Lunar Brace")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition physicalWeapon = new PhysicalWeaponCondition(_unit);
            ICondition andCondition = new AndCondition(new ICondition[] { unitStart, physicalWeapon });
            Effect lunarBraceEffect = new LunarBraceEffect(_unit, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, lunarBraceEffect));
        }
        else if (skillName == "Bravery")
        {
            const int value = 5;
            ICondition condition = new TrueCondition();
            Effect specificExtraDamageEffect =
                new SpecificExtraDamageEffect(_unit, value, priority: Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, specificExtraDamageEffect));
        }
        else if (skillName == "Bushido")
        {
            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            Effect specificExtraDamageEffect = new SpecificExtraDamageEffect(_unit, 7,
                priority: Priority.Secondary);
            Effect percentStatDifferenceEffect =
                new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(),
                specificExtraDamageEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(spdAdvantageCondition,
                percentStatDifferenceEffect));
        }
        else if (skillName == "Moon-Twin Wing")
        {
            const int atkSpdPenalty = 5;
            const int percentHp = 25;

            ICondition hpCondition = new HpAbovePercentCondition(_unit, percentHp);
            ICondition spdAdvantageCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Spd);
            ICondition andCondition = new AndCondition(new ICondition[]
            {
                hpCondition,
                spdAdvantageCondition
            });

            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, atkSpdPenalty,
                new StatType[] { StatType.Atk, StatType.Spd }, priority: Priority.Primary);
            Effect percentStatDifferenceEffect =
                new PercentStatDifferenceEffect(_unit, StatType.Spd, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition,
                percentStatDifferenceEffect));
        }
        else if (skillName == "Blue Skies")
        {
            const int extraDamage = 5;
            const int damageReduction = 5;

            ICondition condition = new TrueCondition();
            Effect absoluteDamageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary);
            Effect specificExtraDamageEffect =
                new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition,
                absoluteDamageReductionEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, specificExtraDamageEffect));
        }
        else if (skillName == "Aegis Shield")
        {
            const int defBonus = 6;
            const int resBonus = 3;
            const double firstAttackDamageReduction = 0.5;

            ICondition condition = new TrueCondition();
            Effect defBonusEffect = new BonusEffect(_unit, defBonus, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            Effect resBonusEffect = new BonusEffect(_unit, resBonus, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, defBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, resBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }
        else if (skillName == "Remote Sparrow")
        {
            const int atkSpdBonus = 7;
            const double firstAttackDamageReduction = 0.3;

            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect atkSpdBonusEffect = new BonusEffect(_unit, atkSpdBonus,
                new StatType[] { StatType.Atk, StatType.Spd }, priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, atkSpdBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }
        else if (skillName == "Remote Mirror")
        {
            const int atkBonus = 7;
            const int resBonus = 10;
            const double firstAttackDamageReduction = 0.3;

            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect atkBonusEffect = new BonusEffect(_unit, atkBonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect resBonusEffect = new BonusEffect(_unit, resBonus, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, atkBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, resBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }
        else if (skillName == "Remote Sturdy")
        {
            const int atkBonus = 7;
            const int defBonus = 10;
            const double firstAttackDamageReduction = 0.3;

            ICondition condition = new UnitStartCombatCondition(_unit);
            Effect atkBonusEffect = new BonusEffect(_unit, atkBonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect defBonusEffect = new BonusEffect(_unit, defBonus, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, atkBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, defBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
        }

        else if (skillName == "Fierce Stance")
        {
            const int atkBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, atkBonus, new StatType[] { StatType.Atk },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Darting Stance")
        {
            const int spdBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, spdBonus, new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Steady Stance")
        {
            const int defBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, defBonus, new StatType[] { StatType.Def },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Warding Stance")
        {
            const int resBonus = 8;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, resBonus, new StatType[] { StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Kestrel Stance")
        {
            const int atkSpdBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, atkSpdBonus, new StatType[] { StatType.Atk, StatType.Spd },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Sturdy Stance")
        {
            const int atkDefBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, atkDefBonus, new StatType[] { StatType.Atk, StatType.Def },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Mirror Stance")
        {
            const int atkResBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, atkResBonus, new StatType[] { StatType.Atk, StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Steady Posture")
        {
            const int spdDefBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, spdDefBonus, new StatType[] { StatType.Spd, StatType.Def },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Swift Stance")
        {
            const int spdResBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, spdResBonus, new StatType[] { StatType.Spd, StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Bracing Stance")
        {
            const int defResBonus = 6;
            const double followUpDamageReduction = 0.1;

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect bonusEffect = new BonusEffect(_unit, defResBonus, new StatType[] { StatType.Def, StatType.Res },
                priority: Priority.Primary);
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, followUpDamageReduction,
                AttackType.FollowUp, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, bonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, damageReductionEffect));
        }
        else if (skillName == "Poetic Justice")
        {
            const int spdPenalty = 4;
            const double extraDamagePercent = 0.15;

            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, spdPenalty,
                new StatType[] { StatType.Spd },
                priority: Priority.Primary);
            Effect extraDamageEffect = new ExtraDamageOfPercentRivalStatEffect(_unit, StatType.Atk, extraDamagePercent,
                priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, extraDamageEffect));
        }
        else if (skillName == "Laguz Friend")
        {
            const double percentReduction = 0.5;
            const double statPenaltyPercentage = 0.5;

            ICondition condition = new TrueCondition();
            Effect neutralizeBonusEffect = new NeutralizeBonusEffect(_unit,
                new StatType[] { StatType.Def, StatType.Res }, priority: Priority.Primary);
            Effect statReductionEffect = new StatReductionEffect(_unit, statPenaltyPercentage,
                new StatType[] { StatType.Def, StatType.Res }, priority: Priority.Primary);
            Effect percentReductionEffect =
                new SpecificPercentReductionAllAttacks(_unit, percentReduction, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, neutralizeBonusEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, statReductionEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, percentReductionEffect));
        }
        else if (skillName == "Chivalry")
        {
            const int extraDamage = 2;
            const int damageReduction = 2;

            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalHpCondition = new HpFullCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new ICondition[] { unitStart, rivalHpCondition });
            Effect extraDamageEffect = new SpecificExtraDamageEffect(_unit, extraDamage, priority: Priority.Secondary);
            Effect absoluteDamageReductionEffect =
                new AbsoluteDamageReductionEffect(_unit, damageReduction, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, extraDamageEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition,
                absoluteDamageReductionEffect));
        }
        else if (skillName == "Dragon's Wrath")
        {
            const double firstAttackDamageReduction = 0.25;
            const double extraDamagePercentage = 0.25;

            ICondition condition = new TrueCondition();
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit,
                firstAttackDamageReduction, AttackType.FirstAttack, priority: Priority.Secondary);
            ICondition atkGreaterThanResCondition =
                new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Atk, StatType.Res);
            Effect dragonWrathEffect = new DragonsWrathEffect(_unit, StatType.Atk, StatType.Res, extraDamagePercentage,
                priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, damageReductionEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(atkGreaterThanResCondition,
                dragonWrathEffect));
        }
        else if (skillName == "Prescience")
        {
            const int atkResPenalty = 5;
            const double firstAttackReduction = 0.30;

            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, atkResPenalty,
                new StatType[] { StatType.Atk, StatType.Res }, priority: Priority.Primary);
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalUsesMagicOrBow = new OrCondition(new ICondition[]
            {
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic),
                new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow)
            });
            ICondition combinedCondition = new OrCondition(new ICondition[]
            {
                unitStart,
                rivalUsesMagicOrBow
            });
            Effect damageReductionEffect = new SpecificPercentReductionForAttackEffect(_unit, firstAttackReduction,
                AttackType.FirstAttack, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(combinedCondition,
                damageReductionEffect));
        }
        else if (skillName == "Extra Chivalry")
        {
            const int change = 5;
            const int hpPercent = 50;

            ICondition hpCondition = new HpAbovePercentCondition(_unit.ActualRival, hpPercent);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, change,
                new StatType[] { StatType.Atk, StatType.Spd, StatType.Def }, priority: Priority.Primary);
            Effect damageReductionEffect = new HpPercentDamageReductionEffect(_unit, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(new TrueCondition(),
                damageReductionEffect));
        }
        else if (skillName == "Guard Bearing")
        {
            const int penalty = 4;

            ICondition condition = new TrueCondition();
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, penalty,
                new StatType[] { StatType.Spd, StatType.Def }, priority: Priority.Primary);
            ICondition firstCombatCondition = new FirstCombatCondition(_unit);
            Effect firstCombatReductionEffect =
                new SpecificPercentReductionAllAttacks(_unit, 0.6, priority: Priority.Secondary);
            ICondition notCondition = new NegationCondition(firstCombatCondition);
            Effect notFirstCombatReductionEffect =
                new SpecificPercentReductionAllAttacks(_unit, 0.3, priority: Priority.Secondary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(condition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(firstCombatCondition,
                firstCombatReductionEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(notCondition,
                notFirstCombatReductionEffect));
        }
        else if (skillName == "Divine Recreation")
        {
            ICondition hpRivalCondition = new HpAbovePercentCondition(_unit.ActualRival, 50);
            Effect penaltyEffect = new PenaltyEffect(_unit.ActualRival, 4,
                new StatType[] { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd },
                priority: Priority.Primary);
            Effect damageReductionEffect =
                new SpecificPercentReductionForAttackEffect(_unit, 0.3, AttackType.FirstAttack,
                    priority: Priority.Secondary);
            Effect divineRecreationEffect = new DivineRecreationEffect(_unit, priority: Priority.Tertiary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition, penaltyEffect));
            conditionEffectPairs.AddConditionEffectPair(
                new ConditionEffectPair(hpRivalCondition, damageReductionEffect));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpRivalCondition,
                divineRecreationEffect));
        }
        else if (skillName == "Sol")
        {
            const double percent = 0.25;
            ICondition noCondition = new TrueCondition();
            Effect healingEffect = new HealingEffect(_unit, Priority.Primary, percent);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(noCondition, healingEffect));
        }
        else if (skillName == "Nosferatu")
        {
            const double percent = 0.5;
            ICondition weaponCondition = new UnitWeaponCondition(_unit, WeaponType.Magic);
            Effect healingEffect = new HealingEffect(_unit, Priority.Primary, percent);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(weaponCondition, healingEffect));
        }
        else if (skillName == "Solar Brace")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            const double percent = 0.5;
            Effect healingEffect = new HealingEffect(_unit, Priority.Primary, percent);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, healingEffect));
        }
        else if (skillName == "Windsweep")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition weaponCondition = new UnitWeaponCondition(_unit, WeaponType.Sword);
            ICondition rivalWeaponCondition = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword);

            ICondition andCondition = new AndCondition(new ICondition[]
            {
                unitStart, weaponCondition,
                rivalWeaponCondition
            });

            Effect negationCounterAttack = new NegationCounterAttackEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationCounterAttack));
        }
        else if (skillName == "Surprise Attack")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition weaponCondition = new UnitWeaponCondition(_unit, WeaponType.Bow);
            ICondition rivalWeaponCondition = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow);

            ICondition andCondition = new AndCondition(new ICondition[]
            {
                unitStart, weaponCondition,
                rivalWeaponCondition
            });

            Effect negationCounterAttack = new NegationCounterAttackEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationCounterAttack));
        }
        else if (skillName == "Hliðskjálf")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition weaponCondition = new UnitWeaponCondition(_unit, WeaponType.Magic);
            ICondition rivalWeaponCondition = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic);

            ICondition andCondition = new AndCondition(new ICondition[]
            {
                unitStart, weaponCondition,
                rivalWeaponCondition
            });

            Effect negationCounterAttack = new NegationCounterAttackEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationCounterAttack));
        }
        else if (skillName == "Null C-Disrupt")
        {
            ICondition trueCondition = new TrueCondition();
            Effect neutralizeNegationCounterAttack = new NeutralizeNegationCounterAttackEffect(_unit,
                Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeNegationCounterAttack));
        }
        else if (skillName == "Laws of Sacae")
        {
            int bonus = 6;
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            Effect bonusEffect = new BonusEffect(_unit, bonus, new StatType[]
            {
                StatType.Atk, StatType.Spd,
                StatType.Def, StatType.Res
            }, priority: Priority.Primary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusEffect));

            ICondition rivalUseSword = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword);
            ICondition rivalUseLance = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance);
            ICondition rivalUseAxe = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe);
            ICondition rivalWeapon = new OrCondition(new ICondition[] { rivalUseSword, rivalUseLance, rivalUseAxe });
            ICondition spdAdvantage = new CombatSpeedAdvantageCondition(_unit, _unit.ActualRival);

            ICondition andCondition = new AndCondition(new[] { rivalWeapon, spdAdvantage });
            Effect negationCounterAttack = new NegationCounterAttackEffect(_unit.ActualRival, Priority.Tertiary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationCounterAttack));
        }
        else if (skillName == "Eclipse Brace")
        {
            double percentOfDef = 0.3;
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition physicalWeapon = new PhysicalWeaponCondition(_unit);
            Effect extraDamage =
                new ExtraDamageOfPercentRivalStatEffect(_unit, StatType.Def, percentOfDef, Priority.Secondary);
            ICondition andCondition = new AndCondition(new[] { unitStart, physicalWeapon });
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, extraDamage));

            double percentOfHealing = 0.5;
            Effect healing = new HealingEffect(_unit, Priority.Primary, percentOfHealing);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, healing));
        }
        else if (skillName == "Resonance")
        {
            int amountOfHp = 2;
            ICondition unitWeapon = new UnitWeaponCondition(_unit, WeaponType.Magic);
            ICondition unitHp = new HpAboveAmountCondition(_unit, amountOfHp);
            ICondition andCondition = new AndCondition(new[] { unitWeapon, unitHp });
            int damageAmount = 1;
            Effect damageBeforeCombat = new DamageBeforeCombatEffect(_unit, Priority.Primary, damageAmount);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageBeforeCombat));

            int extraDamageAmount = 3;
            Effect extraDamage = new SpecificExtraDamageEffect(_unit, extraDamageAmount, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, extraDamage));
        }
        else if (skillName == "Flare")
        {
            ICondition unitWeapon = new UnitWeaponCondition(_unit, WeaponType.Magic);
            int percentInt = 20;
            Effect percentStatPenalty = new PercentStatPenaltyEffect(_unit.ActualRival, percentInt, new[]
                { StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitWeapon, percentStatPenalty));

            double percentOfHealing = 0.5;
            Effect healing = new HealingEffect(_unit, Priority.Primary, percentOfHealing);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitWeapon, healing));
        }
        else if (skillName == "Fury")
        {
            int bonus = 4;
            ICondition trueCondition = new TrueCondition();
            Effect bonusEffect = new BonusEffect(_unit, bonus, new StatType[]
            {
                StatType.Atk, StatType.Spd,
                StatType.Def, StatType.Res
            }, priority: Priority.Primary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, bonusEffect));
            int damage = 8;
            Effect damageAftercombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, damageAftercombat));
        }

        else if (skillName == "Atk/Spd Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Atk, StatType.Spd }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "Atk/Def Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Atk, StatType.Def }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "Atk/Res Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Atk, StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "Spd/Def Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Spd, StatType.Def }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "Spd/Res Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Spd, StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "Def/Res Push")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int bonusChange = 7;
            Effect bonus = new BonusEffect(_unit, bonusChange, new[] { StatType.Def, StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, bonus));

            ICondition hasUnitAttacked = new HasUnitAttackedCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, hasUnitAttacked });
            int damage = 5;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, damageAfterCombat));
        }
        else if (skillName == "True Dragon Wall")
        {
            ICondition resAdvantage = new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res, StatType.Res);
            Effect trueDragonWallEffect = new TrueDragonWallEffect(_unit, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(resAdvantage, trueDragonWallEffect));

            ICondition allyWeapon = new AllyWeaponCondition(_unit, WeaponType.Magic);
            int extraHp = 7;
            Effect healing = new HealingAfterCombatEffect(_unit, Priority.Quinary, extraHp);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(allyWeapon, healing));
        }
        else if (skillName == "Scendscale")
        {
            ICondition trueCondition = new TrueCondition();
            double percentOfStat = 0.25;
            Effect extraDamage =
                new PercentOfUnitStatDamageEffect(_unit, StatType.Atk, percentOfStat, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, extraDamage));

            ICondition unitHasAttacked = new HasUnitAttackedCondition(_unit);
            int damage = 7;
            Effect damageAfterCombat = new DamageAfterCombatEffect(_unit, Priority.Quinary, damage);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitHasAttacked, damageAfterCombat));
        }
        else if (skillName == "Mastermind")
        {
            int hpAmount = 2;
            ICondition hpCondition = new HpAboveAmountCondition(_unit, hpAmount);
            int damageAmount = 1;
            Effect damageBeforeCombat = new DamageBeforeCombatEffect(_unit, Priority.Primary, damageAmount);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpCondition, damageBeforeCombat));

            ICondition unitStart = new UnitStartCombatCondition(_unit);
            int bonus = 9;
            Effect bonusAtkSpd = new BonusEffect(_unit, bonus, new[] { StatType.Atk, StatType.Spd }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusAtkSpd));

            Effect mastermind = new MastermindEffect(_unit, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, mastermind));
        }
        else if (skillName == "Bewitching Tome")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition rivalBowWeapon = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow);
            ICondition rivalMagicWeapon = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic);
            ICondition orWeaponCondition = new OrCondition(new[] { rivalBowWeapon, rivalMagicWeapon });

            ICondition finalCondition = new OrCondition(new[] { unitStart, orWeaponCondition });

            Effect bewitchingTome = new BewitchingTomeEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(finalCondition, bewitchingTome));

            int bonusAmount = 5;
            Effect bonusEffect = new BonusEffect(_unit, bonusAmount, new[]
            {
                StatType.Atk, StatType.Def,
                StatType.Res, StatType.Spd
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(finalCondition, bonusEffect));

            int percentBonus = 20;
            Effect percentSpdBaseEffect = new PercentSpdBaseBonusEffect(_unit, percentBonus,
                new[] { StatType.Atk, StatType.Spd }, Priority.Primary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(finalCondition, percentSpdBaseEffect));

            double percentOfReduction = 0.3;
            Effect percentReducionDamage = new SpecificPercentReductionForAttackEffect(_unit, percentOfReduction,
                AttackType.FirstAttack, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(finalCondition, percentReducionDamage));

            int hpExtra = 7;
            Effect healingAfterCombat = new HealingAfterCombatEffect(_unit, Priority.Quinary, hpExtra);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(finalCondition, healingAfterCombat));
        }
        else if (skillName == "Quick Riposte")
        {
            int hpPercent = 60;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, hpPercent);
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, rivalStart });
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, guaranteedFollowUp));
        }
        else if (skillName == "Follow-Up Ring")
        {
            int percent = 50;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, guaranteedFollowUp));
        }
        else if (skillName == "Wary Fighter")
        {
            int percent = 50;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            Effect negationFollowUpUnit = new NegationFollowUpEffect(_unit, Priority.Tertiary);
            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, negationFollowUpUnit));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, negationFollowUpRival));
        }
        else if (skillName == "Piercing Tribute")
        {
            ICondition trueCondition = new TrueCondition();
            Effect neutralizeGuaranteddFollowUp =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeGuaranteddFollowUp));
        }
        else if (skillName == "Mjölnir")
        {
            ICondition trueCondition = new TrueCondition();
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeNegationFollowUp));
        }
        else if (skillName == "Brash Assault")
        {
            int hpPercent = 99;
            ICondition hpBelowPercent = new HpBelowPercentCondition(_unit, hpPercent);
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition firstAndCondition = new AndCondition(new[] { hpBelowPercent, unitStart });

            ICondition hpRivalFull = new HpFullCondition(_unit.ActualRival);
            ICondition secondAndCondition = new AndCondition(new[] { unitStart, hpRivalFull });

            ICondition orCondition = new OrCondition(new[] { firstAndCondition, secondAndCondition });
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount,
                new[] { StatType.Def, StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(orCondition, penaltyForRival));

            double percentReduction = 0.3;
            Effect damageReduce = new SpecificPercentReductionForAttackEffect(_unit, percentReduction,
                AttackType.FirstAttack, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(orCondition, damageReduce));


            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(orCondition, guaranteedFollowUp));

            Effect brashAssault = new BrashAssaultEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(orCondition, brashAssault));
        }
        else if (skillName == "Melee Breaker")
        {
            int hpPercent = 50;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, hpPercent);
            ICondition rivalSword = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Sword);
            ICondition rivalLance = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance);
            ICondition rivalAxe = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe);
            ICondition orWeaponCondition = new OrCondition(new[] { rivalSword, rivalLance, rivalAxe });

            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, orWeaponCondition });

            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, guaranteedFollowUp));

            Effect negationFollowUp = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationFollowUp));
        }
        else if (skillName == "Range Breaker")
        {
            int hpPercent = 50;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, hpPercent);
            ICondition rivalMagic = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic);
            ICondition rivalBow = new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow);

            ICondition orWeaponCondition = new OrCondition(new[] { rivalMagic, rivalBow });

            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, orWeaponCondition });

            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, guaranteedFollowUp));

            Effect negationFollowUp = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationFollowUp));
        }
        else if (skillName == "Pegasus Flight")
        {
            ICondition trueCondition = new TrueCondition();
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Atk,
                StatType.Def
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, penaltyForRival));

            ICondition baseSpd = new BaseSpeedToleranceCondition(_unit, _unit.ActualRival);
            Effect percentDifferenceRes = new PercentDifferencefStatPenaltyEffect(_unit.ActualRival, 0,
                new[] { StatType.Atk, StatType.Def }, Priority.Primary, StatType.Res);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(baseSpd, percentDifferenceRes));


            ICondition sumStat = new SumStatsAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Res);

            ICondition andCondition = new AndCondition(new[] { baseSpd, sumStat });

            Effect negationFollowUp = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationFollowUp));
        }

        else if (skillName == "Wyvern Flight")
        {
            ICondition trueCondition = new TrueCondition();
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Atk,
                StatType.Def
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, penaltyForRival));

            ICondition baseSpd = new BaseSpeedToleranceCondition(_unit, _unit.ActualRival);
            Effect percentDifferenceDef = new PercentDifferencefStatPenaltyEffect(_unit.ActualRival, 0,
                new[] { StatType.Atk, StatType.Def }, Priority.Primary, StatType.Def);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(baseSpd, percentDifferenceDef));

            ICondition sumStat = new SumStatsAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd, StatType.Def);

            ICondition andCondition = new AndCondition(new[] { baseSpd, sumStat });

            Effect negationFollowUp = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationFollowUp));
        }
        else if (skillName == "Null Follow-Up")
        {
            ICondition trueCondition = new TrueCondition();
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            Effect neutralizeGuaranteedFollowUpRival =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeNegationFollowUp));
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeGuaranteedFollowUpRival));
        }
        else if (skillName == "Sturdy Impact")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            int bonusAtk = 6;
            Effect bonusAtkEffect = new BonusEffect(_unit, bonusAtk, new[] { StatType.Atk }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusAtkEffect));

            int bonusDef = 10;
            Effect bonusDefEffect = new BonusEffect(_unit, bonusDef, new[] { StatType.Def }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusDefEffect));

            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, negationFollowUpRival));
        }
        else if (skillName == "Mirror Impact")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            int bonusAtk = 6;
            Effect bonusAtkEffect = new BonusEffect(_unit, bonusAtk, new[] { StatType.Atk }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusAtkEffect));

            int bonusRes = 10;
            Effect bonusDefEffect = new BonusEffect(_unit, bonusRes, new[] { StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusDefEffect));

            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, negationFollowUpRival));
        }
        else if (skillName == "Swift Impact")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            int bonusSpd = 6;
            Effect bonusAtkEffect = new BonusEffect(_unit, bonusSpd, new[] { StatType.Spd }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusAtkEffect));

            int bonusRes = 10;
            Effect bonusDefEffect = new BonusEffect(_unit, bonusRes, new[] { StatType.Res }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusDefEffect));

            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, negationFollowUpRival));
        }
        else if (skillName == "Steady Impact")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            int bonusSpd = 6;
            Effect bonusAtkEffect = new BonusEffect(_unit, bonusSpd, new[] { StatType.Spd }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusAtkEffect));

            int bonusDef = 10;
            Effect bonusDefEffect = new BonusEffect(_unit, bonusDef, new[] { StatType.Def }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, bonusDefEffect));

            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, negationFollowUpRival));
        }
        else if (skillName == "Slick Fighter")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, rivalStart });

            Effect neutralizePenalty = new NeutralizePenaltyEffect(_unit, new[]
            {
                StatType.Atk,
                StatType.Def, StatType.Res, StatType.Spd
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, neutralizePenalty));

            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, guaranteedFollowUp));
        }
        else if (skillName == "Wily Fighter")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, rivalStart });
            Effect neutralizeBonus = new NeutralizeBonusEffect(_unit.ActualRival, new[]
            {
                StatType.Atk,
                StatType.Def, StatType.Res, StatType.Spd
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, neutralizeBonus));
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, guaranteedFollowUp));
        }
        else if (skillName == "Savvy Fighter")
        {
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);

            Effect neutralizeGuaranteedFollowUp =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart,
                neutralizeGuaranteedFollowUp));

            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart,
                neutralizeNegationFollowUp));

            int tolerance = 4;
            ICondition statTolerance =
                new CombatStatToleranceCondition(_unit, _unit.ActualRival, StatType.Spd, tolerance);
            ICondition andCondition = new AndCondition(new[] { rivalStart, statTolerance });
            double percentReduction = 0.3;
            Effect reduceDamage = new SpecificPercentReductionForAttackEffect(_unit, percentReduction,
                AttackType.FirstAttack, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, reduceDamage));
        }
        else if (skillName == "Flow Force")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, neutralizeNegationFollowUp));

            Effect neutralizePenalty =
                new NeutralizePenaltyEffect(_unit, new[] { StatType.Atk, StatType.Spd }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, neutralizePenalty));
        }
        else if (skillName == "Flow Refresh")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, neutralizeNegationFollowUp));

            int hpExtra = 10;
            Effect hpAfterCombat = new HealingAfterCombatEffect(_unit, Priority.Quinary, hpExtra);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, hpAfterCombat));
        }
        else if (skillName == "Flow Feather")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, neutralizeNegationFollowUp));

            int tolerance = 10;
            ICondition statTolerance =
                new CombatStatToleranceCondition(_unit, _unit.ActualRival, StatType.Spd, tolerance);
            ICondition andCondition = new AndCondition(new[] { unitStart, statTolerance });
            double percent = 0.7;
            Effect damageFromPercentDifference =
                new DamageFromPercentDifferenceOfStatEffect(_unit, Priority.Secondary, percent, StatType.Res);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition,
                damageFromPercentDifference));
        }
        else if (skillName == "Flow Flight")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);

            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(unitStart, neutralizeNegationFollowUp));

            int tolerance = 10;
            ICondition statTolerance =
                new CombatStatToleranceCondition(_unit, _unit.ActualRival, StatType.Spd, tolerance);
            ICondition andCondition = new AndCondition(new[] { unitStart, statTolerance });
            double percent = 0.7;
            Effect damageFromPercentDifference =
                new DamageFromPercentDifferenceOfStatEffect(_unit, Priority.Secondary, percent, StatType.Def);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition,
                damageFromPercentDifference));
        }
        else if (skillName == "Binding Shield")
        {
            ICondition spdAdvantage = new CombatSpeedAdvantageCondition(_unit, _unit.ActualRival);
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(spdAdvantage, guaranteedFollowUp));

            Effect negationFollowUpRival = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(spdAdvantage, negationFollowUpRival));


            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition andCondition = new AndCondition(new[] { spdAdvantage, unitStart });
            Effect negationCounterAttack = new NegationCounterAttackEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, negationCounterAttack));
        }
        else if (skillName == "Sun-Twin Wing")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int penaltyAmount = 5;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount,
                new[] { StatType.Spd, StatType.Def }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, penaltyForRival));

            Effect neutralizeGuaranteedFollowUpRival =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent,
                neutralizeGuaranteedFollowUpRival));

            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent,
                neutralizeNegationFollowUp));
        }
        else if (skillName == "Dragon's Ire")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Atk,
                StatType.Res
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, penaltyForRival));

            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, guaranteedFollowUp));

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, rivalStart });

            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition,
                neutralizeNegationFollowUp));
        }
        else if (skillName == "Black Eagle Rule")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, guaranteedFollowUp));
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, rivalStart });

            double percentReduction = 0.8;
            Effect reduceDamageFollowUp = new SpecificPercentReductionForAttackEffect(_unit, percentReduction,
                AttackType.FollowUp, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, reduceDamageFollowUp));
        }
        else if (skillName == "Blue Lion Rule")
        {
            ICondition statAdvantge = new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Def, StatType.Def);
            Effect percentStatDifference = new PercentStatDifferenceEffect(_unit, StatType.Def, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(statAdvantge, percentStatDifference));

            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            Effect guaranteedFollowUp = new GuaranteedFollowUpEffect(_unit, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(rivalStart, guaranteedFollowUp));
        }
        else if (skillName == "New Divinity")
        {
            int percent = 25;
            ICondition hpAbovePercent = new HpAbovePercentCondition(_unit, percent);
            int penaltyAmount = 5;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Atk,
                StatType.Res
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(hpAbovePercent, penaltyForRival));

            ICondition statAdvantage = new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res, StatType.Res);
            ICondition andCondition = new AndCondition(new[] { hpAbovePercent, statAdvantage });
            Effect percentStatDifference = new PercentStatDifferenceEffect(_unit, StatType.Res, Priority.Secondary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(andCondition, percentStatDifference));

            int percentHpInitial = 40;
            ICondition hpAbovePercentInitial = new HpAbovePercentCondition(_unit, percentHpInitial);
            Effect negationFollowUp = new NegationFollowUpEffect(_unit.ActualRival, Priority.Tertiary);
            conditionEffectPairs.AddConditionEffectPair(
                new ConditionEffectPair(hpAbovePercentInitial, negationFollowUp));
        }
        else if (skillName == "Phys. Null Follow")
        {
            ICondition trueCondition = new TrueCondition();
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Spd,
                StatType.Def
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, penaltyForRival));

            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeNegationFollowUp));

            Effect neutralizeGuaranteedFollowUpRival =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeGuaranteedFollowUpRival));

            double reduction = 0.5;
            Effect reductionOfReduction =
                new ReductionOfReductionDamageEffect(_unit.ActualRival, Priority.Secondary, reduction);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, reductionOfReduction));
        }
        else if (skillName == "Mag. Null Follow")
        {
            ICondition trueCondition = new TrueCondition();
            int penaltyAmount = 4;
            Effect penaltyForRival = new PenaltyEffect(_unit.ActualRival, penaltyAmount, new[]
            {
                StatType.Spd,
                StatType.Res
            }, Priority.Primary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, penaltyForRival));

            Effect neutralizeNegationFollowUp = new NeutralizeNegationFollowUpEffect(_unit, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeNegationFollowUp));

            Effect neutralizeGuaranteedFollowUpRival =
                new NeutralizeGuaranteedFollowUpEffect(_unit.ActualRival, Priority.Quaternary);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition,
                neutralizeGuaranteedFollowUpRival));

            double reduction = 0.5;
            Effect reductionOfReduction =
                new ReductionOfReductionDamageEffect(_unit.ActualRival, Priority.Primary, reduction);
            conditionEffectPairs.AddConditionEffectPair(new ConditionEffectPair(trueCondition, reductionOfReduction));
        }
        else
        {
            throw new InvalidSkillNameException();
        }
    }
}