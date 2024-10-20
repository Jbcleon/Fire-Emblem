using Fire_Emblem.CombatManagement;
using Fire_Emblem.CombatManagement.Processors;
using Fire_Emblem.Enums;
using Fire_Emblem.Exceptions;
using Fire_Emblem.Views;

namespace Fire_Emblem;

public class Units
{
    private readonly List<Unit> _units = new List<Unit>();

    public void AddUnit(Unit unit)
    {
        _units.Add(unit);
    }

    public int GetCount()
    {
        return _units.Count;
    }


    public Unit GetUnit(int index)
    {
        return _units[index];
    }

    public void RemoveUnitsWithZeroHp()
    {
        _units.RemoveAll(unit => unit.CombatStats.GetValue(StatType.HP) == 0);
    }

    public bool AnyUnitAlive()
    {
        return _units.Any(unit => unit.CombatStats.GetValue(StatType.HP) > 0);
    }

    public void InitializeCombatStats()
    {
        foreach (Unit unit in _units)
        {
            UnitCombatStatsManager.InitializeCombatStats(unit);
        }
    }

    public void ApplyBaseStatSkills()
    {
        foreach (Unit unit in _units)
        {
            BaseStatSkillApplier baseStatSkillApplier = new BaseStatSkillApplier(unit);
            baseStatSkillApplier.ApplyBaseStatModifyingSkills();
        }
    }


    public HashSet<string> GetUnitsNameSet()
    {
        HashSet<string> unitsNameSet = new HashSet<string>();
        foreach (Unit unit in _units)
        {
            unitsNameSet.Add(unit.UnitInfo.GetAttribute(UnitStringAtribute.Name));
        }

        return unitsNameSet;
    }


    public void DisplayEffects()
    {
        foreach (Unit unit in _units)
        {
            EffectLogGenerator effectLogGenerator = new EffectLogGenerator(unit);
            effectLogGenerator.GenerateAlterEffectLogs();
            SkillsManagerView.ShowAlterEffect(unit);
            NeutralizerEffectProcessor neutralizerEffectProcessor = new NeutralizerEffectProcessor(unit);
            neutralizerEffectProcessor.ProcessNeutralizedEffects();
            SkillsManagerView.ShowNeutralizedEffects(unit);
        }
    }

    public void ValidateSkills()
    {
        foreach (Unit unit in _units)
        {
            int maxAmountOfSkills = 2;
            if (unit.SkillsNames.GetCount() > maxAmountOfSkills || HasDuplicateSkills(unit.SkillsNames))
            {
                throw new InvalidTeamException();
            }
        }
    }

    private bool HasDuplicateSkills(Skills skillsOfUnit)
    {
        HashSet<string> skillsSet = skillsOfUnit.GetSkillsSet();
        return skillsSet.Count != skillsOfUnit.GetCount();
    }
}