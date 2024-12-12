using HCML.Mechanical.ViewModels;

namespace HCML.Mechanical.Calculator
{
    public interface IPofCalculation
    {
        // MechanicalComponentViewModel ComponentViewModel
        // {
        //     set;
        // }

        void SetComponentViewModel(MechanicalComponentViewModel model);
        decimal ArtRbiDateVal { get; }
        //decimal ArtRbiDate();
        decimal ArtPlanDateVal { get; }
        //decimal ArtPlanDate();
        decimal TotalDfRbiDateVal { get; }
        //decimal TotalDfRbiDate();
        decimal TotalDfPlanDateVal { get; }
        //decimal TotalDfPlanDate();

    }
    
}