using Fire_Emblem.Conditions;
using Fire_Emblem.Effects;
using Fire_Emblem.Effects.Alters;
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
        EffectCollection primaryEffects = new EffectCollection();
        ConditionCollection primaryConditions = new ConditionCollection();

        EffectCollection damageEffects = new EffectCollection();
        ConditionCollection damageConditions = new ConditionCollection();

        if (skillName == "HP +15")
        {
            int change = 15;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new AlterStatBaseEffect(_unit, change, new List<StatType> { StatType.HP }));
        }
        else if (skillName == "Fair Fight")
        {
            int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new BonusEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Will to Win")
        {
            const int change = 8;
            const int percent = 50;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Single-Minded")
        {
            const int change = 8;
            primaryConditions.AddCondition(new MostRecentOpponentCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Ignis")
        {
            int change = (int)Math.Floor(_unit.BaseStats.GetValue(StatType.Atk) * 0.5);
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffectForAttack(_unit, change, new List<StatType> { StatType.Atk },
                AttackType.FirstAttack));
        }
        else if (skillName == "Perceptive")
        {
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new PerceptiveEffect(_unit));
        }
        else if (skillName == "Tome Precision")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Magic));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Attack +6")
        {
            const int change = 6;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Speed +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Defense +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Wrath")
        {
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new WrathEffect(_unit));
        }
        else if (skillName == "Resolve")
        {
            int percent = 75;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            const int change = 7;
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Resistance +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Atk/Def +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Atk/Res +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Spd/Res +5")
        {
            const int change = 5;
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Deadly Blade")
        {
            const int change = 8;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Death Blow")
        {
            const int change = 8;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Armored Blow")
        {
            const int change = 8;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Darting Blow")
        {
            const int change = 8;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Warding Blow")
        {
            const int change = 8;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Swift Sparrow")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Sturdy Blow")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Mirror Strike")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Steady Blow")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Swift Strike")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Bracing Blow")
        {
            const int change = 6;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Brazen Atk/Spd")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Brazen Atk/Def")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Def }));
        }
        else if (skillName == "Brazen Atk/Res")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk, StatType.Res }));
        }
        else if (skillName == "Brazen Spd/Def")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Def }));
        }
        else if (skillName == "Brazen Spd/Res")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd, StatType.Res }));
        }
        else if (skillName == "Brazen Def/Res")
        {
            const int change = 10;
            const int percent = 80;
            primaryConditions.AddCondition(new HpBelowPercentCondition(_unit, percent));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Fire Boost")
        {
            const int change = 6;
            const int advantage = 3;
            primaryConditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Wind Boost")
        {
            const int change = 6;
            const int advantage = 3;
            primaryConditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Earth Boost")
        {
            const int change = 6;
            const int advantage = 3;
            primaryConditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Water Boost")
        {
            const int change = 6;
            const int advantage = 3;
            primaryConditions.AddCondition(new HpAdvantageCondition(_unit, _unit.ActualRival, advantage));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Chaos Style")
        {
            const int change = 3;
            ICondition chaosStyleCondition = new ChaosStyleCondition(_unit, _unit.ActualRival);
            ICondition unitStartCombat = new UnitStartCombatCondition(_unit);
            primaryConditions.AddCondition(new AndCondition(new List<ICondition> { chaosStyleCondition, unitStartCombat }));
            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Spd }));
        }


        else if (skillName == "Blinding Flash")
        {
            const int change = 4;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit));
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Not *Quite*")
        {
            const int change = 4;
            primaryConditions.AddCondition(new UnitStartCombatCondition(_unit.ActualRival));
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Stunning Smile")
        {
            const int change = 8;
            primaryConditions.AddCondition(new GenderCondition(_unit.ActualRival, GenderType.Male));
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Spd }));
        }
        else if (skillName == "Disarming Sigh")
        {
            const int change = 8;
            primaryConditions.AddCondition(new GenderCondition(_unit.ActualRival, GenderType.Male));
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Charmer")
        {
            const int change = 3;
            primaryConditions.AddCondition(new MostRecentOpponentCondition(_unit));
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Spd }));
        }
        else if (skillName == "Luna")
        {
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new LunaEffect(_unit.ActualRival));
        }
        else if (skillName == "Belief in Love")
        {
            const int change = 5;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalHpFull = new HpFullCondition(_unit.ActualRival);
            ICondition condition = new OrCondition(new List<ICondition> { rivalStartsCombat, rivalHpFull });
            primaryConditions.AddCondition(condition);
            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                new List<StatType> { StatType.Atk, StatType.Def }));
        }


        else if (skillName == "Beorc's Blessing")
        {
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Agnea's Arrow")
        {
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName == "Soulblade")
        {
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            primaryEffects.AddEffect(new SoulbladeEffect(_unit.ActualRival));
        }
        else if (skillName == "Sandstorm")
        {
            primaryConditions.AddCondition(new TrueCondition());
            primaryEffects.AddEffect(new SandstormEffect(_unit));
        }
        else if (skillName == "Sword Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            primaryEffects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Lance Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Lance));
            primaryEffects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Sword Power")
        {
            const int defChange = 10;
            const int atkChange = 10;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            primaryEffects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Bow));
            primaryEffects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, resChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Lance Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Lance));
            primaryEffects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Axe Power")
        {
            const int atkChange = 10;
            const int defChange = 10;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Axe));
            primaryEffects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, defChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Bow Agility")
        {
            const int spdChange = 12;
            const int atkChange = 6;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Bow));
            primaryEffects.AddEffect(new BonusEffect(_unit, spdChange, new List<StatType> { StatType.Spd }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Sword Focus")
        {
            const int atkChange = 10;
            const int resChange = 10;
            primaryConditions.AddCondition(new UnitWeaponCondition(_unit, WeaponType.Sword));
            primaryEffects.AddEffect(new BonusEffect(_unit, atkChange, new List<StatType> { StatType.Atk }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, resChange, new List<StatType> { StatType.Res }));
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
            primaryConditions.AddCondition(closeDefCondition);

            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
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
            primaryConditions.AddCondition(distantDefCondition);

            primaryEffects.AddEffect(new BonusEffect(_unit, change, new List<StatType> { StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Def, StatType.Res, StatType.Spd }));
        }
        else if (skillName.StartsWith("Lull"))
        {
            int change = 3;
            primaryConditions.AddCondition(new TrueCondition());

            if (skillName == "Lull Atk/Spd")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Spd }));
            }
            else if (skillName == "Lull Atk/Def")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Def }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Def }));
            }
            else if (skillName == "Lull Atk/Res")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Atk, StatType.Res }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Atk, StatType.Res }));
            }
            else if (skillName == "Lull Spd/Def")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Def }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Def }));
            }
            else if (skillName == "Lull Spd/Res")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Spd, StatType.Res }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Spd, StatType.Res }));
            }
            else if (skillName == "Lull Def/Res")
            {
                primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, change,
                    new List<StatType> { StatType.Def, StatType.Res }));
                primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                    new List<StatType> { StatType.Def, StatType.Res }));
            }
        }
        else if (skillName == "Fort. Def/Res")
        {
            int bonusChange = 6;
            int penaltyChange = 2;
            primaryConditions.AddCondition(new TrueCondition());

            primaryEffects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Atk }));
        }
        else if (skillName == "Life and Death")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            primaryConditions.AddCondition(new TrueCondition());

            primaryEffects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Spd }));
            primaryEffects.AddEffect(
                new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def, StatType.Res }));
        }
        else if (skillName == "Solid Ground")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            primaryConditions.AddCondition(new TrueCondition());

            primaryEffects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Def }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Res }));
        }
        else if (skillName == "Still Water")
        {
            int bonusChange = 6;
            int penaltyChange = 5;
            primaryConditions.AddCondition(new TrueCondition());

            primaryEffects.AddEffect(new BonusEffect(_unit, bonusChange, new List<StatType> { StatType.Atk, StatType.Res }));
            primaryEffects.AddEffect(new PenaltyEffect(_unit, penaltyChange, new List<StatType> { StatType.Def }));
        }
        else if (skillName == "Dragonskin")
        {
            int change = 6;
            int percent = 75;

            ICondition rivalStartsCombat = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition rivalHasHighHp = new HpAbovePercentCondition(_unit.ActualRival, percent);
            ICondition dragonskinCondition =
                new OrCondition(new List<ICondition> { rivalStartsCombat, rivalHasHighHp });

            primaryConditions.AddCondition(dragonskinCondition);

            primaryEffects.AddEffect(new BonusEffect(_unit, change,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }
        else if (skillName == "Light and Dark")
        {
            int penaltyChange = 5;
            primaryConditions.AddCondition(new TrueCondition());

            primaryEffects.AddEffect(new PenaltyEffect(_unit.ActualRival, penaltyChange,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new NeutralizePenaltyEffect(_unit,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
            primaryEffects.AddEffect(new NeutralizeBonusEffect(_unit.ActualRival,
                new List<StatType> { StatType.Atk, StatType.Spd, StatType.Def, StatType.Res }));
        }
        else if (skillName == "Dragon Wall")
        {
            damageConditions.AddCondition(new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Res));
            damageEffects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Res));
        }
        else if (skillName == "Dodge")
        {
            damageConditions.AddCondition(new StatAdvantageCondition(_unit, _unit.ActualRival, StatType.Spd));
            damageEffects.AddEffect(new PercentStatDifferenceEffect(_unit, StatType.Spd));
        }
        else if (skillName == "Golden Lotus")
        {
            const double percentReduction = 0.5;
            damageConditions.AddCondition(new PhysicalWeaponCondition(_unit.ActualRival));
            damageEffects.AddEffect(new SpecificPercentReductionForAttackEffect(_unit,percentReduction, AttackType.FirstAttack));
        }
        else if (skillName == "Gentility")
        {
            const int value = 5;
            damageConditions.AddCondition(new TrueCondition());
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Bow Guard")
        {
            const int value = 5;
            damageConditions.AddCondition(new UnitWeaponCondition(_unit.ActualRival, WeaponType.Bow));
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Arms Shield")
        {
            const int value = 7;
            damageConditions.AddCondition(new AdvantageCondition(_unit));
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Axe Guard")
        {
            const int value = 5;
            damageConditions.AddCondition(new UnitWeaponCondition(_unit.ActualRival, WeaponType.Axe));
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Magic Guard")
        {
            const int value = 5;
            damageConditions.AddCondition(new UnitWeaponCondition(_unit.ActualRival, WeaponType.Magic));
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Lance Guard")
        {
            const int value = 5;
            damageConditions.AddCondition(new UnitWeaponCondition(_unit.ActualRival, WeaponType.Lance));
            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));
        }
        else if (skillName == "Sympathetic")
        {
            const int value = 5;
            const int percent = 50;
            ICondition rivalStart = new UnitStartCombatCondition(_unit.ActualRival);
            ICondition unitHp = new HpBelowPercentCondition(_unit, 50);
            ICondition andCondition = new AndCondition(new List<ICondition> { rivalStart, unitHp });
            damageConditions.AddCondition(andCondition);

            damageEffects.AddEffect(new AbsoluteDamageReductionEffect(_unit, value));

        }
        else if (skillName == "Back at You")
        {
            damageConditions.AddCondition(new UnitStartCombatCondition(_unit.ActualRival));
            damageEffects.AddEffect(new HalfLostHpDamageEffect(_unit));
        }
        else if (skillName == "Lunar Brace")
        {
            ICondition unitStart = new UnitStartCombatCondition(_unit);
            ICondition physicalWeapon = new PhysicalWeaponCondition(_unit);
            ICondition andcondition = new AndCondition(new List<ICondition> { unitStart, physicalWeapon });
            damageConditions.AddCondition(andcondition);
            damageEffects.AddEffect(new LunarBraceEffect(_unit));
        }
        else if (skillName == "Bravery")
        {
            const int value = 5;
            damageConditions.AddCondition(new TrueCondition());
            damageEffects.AddEffect(new SpecificExtraDamageEffect(_unit, value));
        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else if (skillName == "")
        {

        }
        else
        {
            throw new InvalidSkillNameException();
        }

        return new Skill(primaryEffects, primaryConditions, damageEffects, damageConditions);
    }
}