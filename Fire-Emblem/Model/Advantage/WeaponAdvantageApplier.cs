using Fire_Emblem.Model;

namespace Fire_Emblem.Advantage;

public class WeaponAdvantageApplier
{
    public void Apply(double wtb, Unit firstUnit, Unit secondUnit)
    {
        if (wtb == 1.2)
        {
            firstUnit.WeaponAdvantage = true;
            secondUnit.WeaponAdvantage = false;
        }
        else if (wtb == 0.8)
        {
            firstUnit.WeaponAdvantage = false;
            secondUnit.WeaponAdvantage = true;
        }
        else
        {
            firstUnit.WeaponAdvantage = false;
            secondUnit.WeaponAdvantage = false;
        }
    }
}