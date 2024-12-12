using HCML.Structure.ViewModels;

namespace HCML.Structure.Calculators
{
    public interface ICraneCalculation
    {
        //CraneCofCriteria CofCriteria { get;}
        CraneRbiResultViewModel Result(CraneRbiResultViewModel  model);
    }
}