using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Calculators
{
    interface IPlatformCalculation
    {
        AssesmentDataViewModel Result(AssesmentDataViewModel data);
    }

    //public class PlatformCalculation : IPlatformCalculation
    //{
    //    private readonly PlatformViewModel _platform;
    //    private readonly PlatformMethodology _methodology;
    //    private readonly PlatformCofCalculation _cofCalculation;

    //    public PlatformCalculation(PlatformViewModel platform, PlatformMethodology methodology)
    //    {
    //        _platform = platform;

    //        _methodology = methodology;
    //        var cof = new CofCategory(platform);
    //        _platform = cof.CalculateImpacts();
    //        _cofCalculation = new PlatformCofCalculation(methodology, _platform, cof);

    //    }

    //    public AssesmentDataViewModel Result(AssesmentDataViewModel data)
    //    {
    //        throw new System.NotImplementedException();
    //    }
    //}
}
