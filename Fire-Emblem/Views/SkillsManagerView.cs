using Fire_Emblem_View;
using Fire_Emblem.CombatManagement.EffectInfo;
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
        ShowEffect(effectInfo.Bonus, unitName, EffectType.Bonus, "");
        ShowEffect(effectInfo.FirstAttackBonus, unitName, EffectType.Bonus, " en su primer ataque");
        ShowEffect(effectInfo.FollowUpBonus, unitName, EffectType.Bonus, " en su Follow-Up");

        ShowEffect(effectInfo.Penalty, unitName, EffectType.Penalty, "");
        ShowEffect(effectInfo.FirstAttackPenalty, unitName, EffectType.Penalty, " en su primer ataque");
        ShowEffect(effectInfo.FollowUpPenalty, unitName, EffectType.Penalty, " en su Follow-Up");
    }

    private static void ShowEffect(AlterEffectInfo effect, string unitName, EffectType effectType, string context)
    {
        string sign = effectType == EffectType.Bonus ? "+" : "-";

        foreach (StatType statType in effect.GetKeys())
        {
            int value = effect.GetValue(statType);
            if (value != 0)
            {
                _view.WriteLine($"{unitName} obtiene {statType}{sign}{value}{context}");
            }
        }
    }

    public static void ShowNeutralizedEffects(Unit unit)
    {
        AppliedEffectInfo effectInfo = unit.AppliedEffectInfo;

        IEnumerable<string> messages = effectInfo.NeutralizedBonusEffectsMessages.GetMessages()
            .Concat(effectInfo.NeutralizedPenaltyEffectsMessages.GetMessages());

        foreach (string message in messages)
        {
            _view.WriteLine($"{message}");
        }
    }
}