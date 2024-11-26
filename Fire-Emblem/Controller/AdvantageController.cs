using Fire_Emblem.Advantage;
using Fire_Emblem.CombatManagement;
using Fire_Emblem.Model;
using Fire_Emblem.Model.CombatManagement;
using Fire_Emblem.Views;

namespace Fire_Emblem.Controller;

public class AdvantageController
{
    private readonly WeaponAdvantageApplier _advantageApplier;
    private readonly Unit _firstUnit;
    private readonly AdvantageLogGenerator _messageGenerator;
    private readonly Unit _secondUnit;
    private readonly WeaponTriangle _weaponTriangle;

    public AdvantageController(Unit firstUnit, Unit secondUnit)
    {
        _firstUnit = firstUnit;
        _secondUnit = secondUnit;
        _weaponTriangle = new WeaponTriangle(_firstUnit, _secondUnit);
        _advantageApplier = new WeaponAdvantageApplier();
        _messageGenerator = new AdvantageLogGenerator();
    }

    public void HandleAdvantage()
    {
        double wtb = _weaponTriangle.GetWtbFromWeaponTriangle();

        string advantageMessage = _messageGenerator.GenerateLog(wtb, _firstUnit, _secondUnit);

        RoundInfoView.ShowAdvantageMessage(advantageMessage);

        _advantageApplier.Apply(wtb, _firstUnit, _secondUnit);
    }
}