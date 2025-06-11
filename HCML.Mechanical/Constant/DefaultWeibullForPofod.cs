
using HCML.Mechanical.Constant;

namespace HCML.Mechanical.Constants
{
    public sealed class DefaultWeibullForPol
    {
        public static readonly WeibullSeverity[] WeibullForPols = new[]
        {
            new WeibullSeverity("Mild",17.5M,16M, 17.5M, 17.5M,17.5M),
            new WeibullSeverity("Moderate",15.5M,14M, 15.5M, 17.5M,17.5M),
            new WeibullSeverity("Severe",13.1M,11.5M, 13.1M, 17.5M,17.5M),
        };
    }
    public sealed class DefaultWeibullForPofod
    {
        public static readonly WeibullSeverity[] WeibullForPofods = new[]
        {
            new WeibullSeverity("Mild",50.5M,50.5M, 33.7M, 50.5M,50.5M),
            new WeibullSeverity("Moderate",23.9M,23.9M, 8M, 50.5M,50.5M),
            new WeibullSeverity("Severe",17.6M,17.6M, 3.5M, 50.5M,50.5M),
        };
    }
    
    public class DfForProtectedEquipment
    {
        public static readonly DfForProtectedEquipment[] DfForProtectedEquipments = new[]
        {
new DfForProtectedEquipment(PsvProtectionEquipment.None,1),
new DfForProtectedEquipment(PsvProtectionEquipment.Minimal,20),
new DfForProtectedEquipment(PsvProtectionEquipment.Minor,200),
new DfForProtectedEquipment(PsvProtectionEquipment.Moderate,750),
new DfForProtectedEquipment(PsvProtectionEquipment.Severe,2000),
        };
        public DfForProtectedEquipment(string condition, decimal value)
        {
            Condition = condition;
            Value = value;
        }

        public string Condition { get; set; }
        public decimal Value { get; set; }
    }

    public sealed class InspectionResults
    {
        public static readonly ConfidenceFactor[] ConfidenceFactors= new[]
        {
            new ConfidenceFactor(InspectionResult.Pass,0.5M,0.7M,0.9M),
            new ConfidenceFactor(InspectionResult.Fail,0.7M,0.95M,0.95M),
            new ConfidenceFactor(LeakTestResult.NoLeak,0.5M,0.7M,0.9M),
            new ConfidenceFactor(LeakTestResult.Leak,0.7M,0.95M,0.95M),
        };
    }

    public class ConfidenceFactor
    {
        public ConfidenceFactor(string inspectionResult, decimal fairlyEffective, decimal usuallyEffective, decimal highlyEffective)
        {
            InspectionResult = inspectionResult;
            FairlyEffective = fairlyEffective;
            UsuallyEffective = usuallyEffective;
            HighlyEffective = highlyEffective;
        }

        public string InspectionResult { get;set;}
        public decimal FairlyEffective  {get;set;}    
        public decimal UsuallyEffective {get;set;}  
        public decimal HighlyEffective  {get;set; }

    }
    public class WeibullSeverity
    {
        public WeibullSeverity(string fluidSeverity, decimal conventional, decimal balanceBellow, decimal pilot, decimal prvWithRuptureDisk, decimal ruptureDisk)
        {
            FluidSeverity = fluidSeverity;
            Conventional = conventional;
            BalanceBellow = balanceBellow;
            Pilot = pilot;
            PRVWithRuptureDisk = prvWithRuptureDisk;
            RuptureDisk = ruptureDisk;
        }

        public string FluidSeverity { get; set; }
        public decimal Conventional { get; set; }
        public decimal BalanceBellow { get; set; }
        public decimal Pilot { get; set; }
        public decimal PRVWithRuptureDisk { get; set; }
        public decimal RuptureDisk { get; set; }
        
    }
}