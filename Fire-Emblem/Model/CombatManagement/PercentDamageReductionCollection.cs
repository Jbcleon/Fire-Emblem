namespace Fire_Emblem.Model.CombatManagement;

public class PercentDamageReductionCollection
{
    private List<double> _percentDamageReductions = new List<double>();

    public void AddPercentDamageReduction(double percentDamageReduction)
    {
        _percentDamageReductions.Add(percentDamageReduction);
    }


    public double CalculateTotalPercentDamageReduction(double reductionOfDamageReductionPercent)
    {
        double totalPercentDamageReduction = 0;
        foreach (double percentDamageReduction in _percentDamageReductions)
        {
            double adjustedPercentDamageReduction = percentDamageReduction * reductionOfDamageReductionPercent;
            totalPercentDamageReduction += adjustedPercentDamageReduction -
                                           (totalPercentDamageReduction * adjustedPercentDamageReduction);
        }

        return totalPercentDamageReduction;
    }

}