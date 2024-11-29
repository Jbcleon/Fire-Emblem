namespace Fire_Emblem.Model.CombatManagement;

public class PercentDamageReductionCollection
{
    private List<double> _percentDamageReductions = new List<double>();

    public void AddPercentDamageReduction(double percentDamageReduction)
    {
        _percentDamageReductions.Add(percentDamageReduction);
    }


    public double CalculateTotalPercentDamageReduction()
    {

        double totalPercentDamageReduction = 0;
        foreach (double percentDamageReduction in _percentDamageReductions)
        {
            totalPercentDamageReduction += percentDamageReduction * (1 - totalPercentDamageReduction);
        }
        return totalPercentDamageReduction;
    }

    public void ApplyReductionOfReductionDamage(double percentReduction)
    {

        for (int i = 0; i < _percentDamageReductions.Count; i++)
        {
            _percentDamageReductions[i] = _percentDamageReductions[i] * percentReduction;
        }
    }


}