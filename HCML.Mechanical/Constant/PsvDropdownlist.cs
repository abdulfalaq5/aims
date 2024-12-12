using System.Collections.Generic;
using HCML.Mechanical.Constant;

namespace HCML.Mechanical.Constants
{
    public sealed class PsvDropdownlist
    {
        
        public static IEnumerable<string> LeakTestResults
        {
            get
            {
                return new[]
                {
                    LeakTestResult.Leak,LeakTestResult.NoLeak
                };
            }
        }
        public static IEnumerable<string> PressureTestResult
        {
            get
            {
                return new[]
                {
PressureTestResultsType.Fail,PressureTestResultsType.Pass
                };
            }
        }
        
        public static IEnumerable<string> PsvInspectionEffectivenesses
        {
            get
            {
                return new[]
                {
                    PsvInspectionEffectiveness.FairlyEffective,
                    PsvInspectionEffectiveness.HighlyEffective,
                    PsvInspectionEffectiveness.UsuallyEffective
                };
            }
        }
        
        public static IEnumerable<OverPressureDemandCase> OverPressureDemandCases
        {
            get
            {
                return new[]
                {
                    new OverPressureDemandCase(OverPressureDemandCase.Fire, 0.004M, 0.1M),
                    new OverPressureDemandCase(OverPressureDemandCase.Lossofcoolingwaterutility ,	0.1M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.ElectricalPowersupplyfailure,	0.08M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Blockeddischarge,	0.1M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Controlvalvefailurefailsafe,	0.1M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Controlvalvefailurefailopposite,	0.02M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Runawaychemicalreaction,	1M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Heatexchangertuberupture,	0.001M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Thermalrelief,	0.1M	,1),
                    new OverPressureDemandCase(OverPressureDemandCase.Liquidoverfilling,	0.1M	,0.1M),
                };
            }
        }
        public static IEnumerable<string> ConditionIfNoProtectionEquipmentIsAvailable
        {
            get
            {
                return new[]
                {
                    PsvProtectionEquipment.None,
                    PsvProtectionEquipment.Minimal,
                    PsvProtectionEquipment.Minor,
                    PsvProtectionEquipment.Moderate,
                    PsvProtectionEquipment.Severe,

                };
            }
        }

        public static IEnumerable<string> PsvType
        {
            get
            {
                return new[]
                {
                    PsvTypes.Conventional,
                    PsvTypes.BalanceBellows,
                    PsvTypes.Pilot,
                    PsvTypes.PRVWithRuptureDisk,
                    PsvTypes.RuptureDisk,
                };
            }
        }

        public static IEnumerable<string> Severity
        {
            get
            {
                return new[]
                {
                    PsvSeverities.Mild,PsvSeverities.Moderate,PsvSeverities.Severe
                };
            }
        }

        public static IEnumerable<string> PsvDischargeLocations
        {
            get
            {
                return new[]
                {
PsvDischargeLocation.Atmosphere,
PsvDischargeLocation.Flare,PsvDischargeLocation.ClosedProcess
                };
            }
        }
    }
}