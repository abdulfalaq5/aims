namespace HCML.Mechanical.Constant
{
    public sealed class PsvProtectionEquipment
    {
        public const string None=  "None";
        public const string Minimal =  "Minimal";
        public const string Minor =  "Minor";
        public const string     Moderate ="Moderate";
        public const string Severe = "Severe";
    }
    public sealed class PsvTypes
    {
        public const string Conventional = "Conventional";
        public const string BalanceBellows = "Balance Bellows";
        public const string Pilot = "Pilot";
        public const string PRVWithRuptureDisk = "PRV with rupture disk";
        public const string RuptureDisk = "Rupture disk";
    }

    public sealed class PsvDischargeLocation
    {
        public const string Atmosphere = "Atmosphere";
        public const string Flare= "Flare";
        public const string ClosedProcess= "Closed Process";
    }

    public sealed class PsvSeverities
    {
        public const string Mild =  "Mild";
        public const string     Moderate ="Moderate";
        public const string Severe = "Severe";
    }

    public sealed class PressureTestResultsType
    {
        public const string Pass = "Pass";
        public const string Fail = "Fail";
    }

    public sealed class LeakTestResult
    {
        public const string NoLeak = "No Leak";
        public const string Leak = "Leak";
    }

    public sealed class InspectionResult {
        public const string Pass = "Pass";
        public const string Fail = "Fail";
        // public const string NoLeak = "No Leak";
        // public const string Leak = "Leak";

    }

    public sealed class PsvInspectionEffectiveness
    {
        public const string FairlyEffective = "Fairly effective";
        public const string UsuallyEffective ="Usually effective";
        public const string HighlyEffective = "Highly effective";
    }
}