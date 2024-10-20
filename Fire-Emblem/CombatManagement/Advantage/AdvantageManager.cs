
using Fire_Emblem.Views;

namespace Fire_Emblem.CombatManagement.Advantage;

public class AdvantageManager
{
    private readonly Unit _firstUnit;
    private readonly Unit _secondUnit;
    private readonly WeaponTriangle _weaponTriangle;
    private readonly WeaponAdvantageApplier _advantageApplier;
    private readonly AdvantageLogGenerator _messageGenerator;

    public AdvantageManager(Unit firstUnit, Unit secondUnit)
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

        string advantageMessage = _messageGenerator.GenerateMessage(wtb, _firstUnit, _secondUnit);

        RoundInfoView.ShowAdvantageMessage(advantageMessage);

        _advantageApplier.Apply(wtb, _firstUnit, _secondUnit);
    }
}
