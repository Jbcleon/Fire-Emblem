using Fire_Emblem_View;
using Fire_Emblem.CombatManagement;
using Fire_Emblem.Enums;

namespace Fire_Emblem.Views;

public static class SkillsManagerView
{
    private static View _view;

    public static void AssignView(View view)
    {
        SkillsManagerView._view = view;
    }

    public static void ShowBonusAndPenalty(AppliedEffectInfo effectInfo, string unitName)
    {
        foreach (KeyValuePair<StatType, int> bonus in effectInfo.Bonus)
        {
            if (bonus.Value != 0)
            {
                _view.WriteLine($"{unitName} obtiene {bonus.Key}+{bonus.Value}");
            }
        }

        foreach (KeyValuePair<StatType, int> firstAttackBonus in effectInfo.FirstAttackBonus)
        {
            if (firstAttackBonus.Value != 0)
            {
                _view.WriteLine(
                    $"{unitName} obtiene {firstAttackBonus.Key}+{firstAttackBonus.Value} en su primer ataque");
            }
        }

        foreach (KeyValuePair<StatType, int> followUpBonus in effectInfo.FollowUpBonus)
        {
            if (followUpBonus.Value != 0)
            {
                _view.WriteLine($"{unitName} obtiene {followUpBonus.Key}+{followUpBonus.Value} en su Follow-Up");
            }
        }

        foreach (KeyValuePair<StatType, int> penalty in effectInfo.Penalty)
        {
            if (penalty.Value != 0)
            {
                _view.WriteLine($"{unitName} obtiene {penalty.Key}-{penalty.Value}");
            }
        }

        foreach (KeyValuePair<StatType, int> firstAttackPenalty in effectInfo.FirstAttackPenalty)
        {
            if (firstAttackPenalty.Value != 0)
            {
                _view.WriteLine(
                    $"{unitName} obtiene {firstAttackPenalty.Key}-{firstAttackPenalty.Value} en su primer ataque");
            }
        }

        foreach (KeyValuePair<StatType, int> followUpPenalty in effectInfo.FollowUpPenalty)
        {
            if (followUpPenalty.Value != 0)
            {
                _view.WriteLine($"{unitName} obtiene {followUpPenalty.Key}-{followUpPenalty.Value} en su Follow-Up");
            }
        }
    }

    public static void ShowNeutralizedEffects(Unit unit)
    {
        AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;
        foreach (string message in effectInfo.NeutralizedBonusEffectsMessages.Concat(effectInfo
                     .NeutralizedPenaltyEffectsMessages))
        {
            _view.WriteLine($"{message}");
        }
    }
}