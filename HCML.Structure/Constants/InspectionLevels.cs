using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Proto;
using MathNet.Numerics.IntegralTransforms;

namespace HCML.Structure.Constants
{
    public struct InspectionLevels
    {
        public const string API_RP_2_SIM_L234 = "API RP 2 SIM L2, L3, L4";
        public const string API_RP_2_SIM_L23 = "API RP 2 SIM L2, L3";
        public const string API_RP_2_SIM_L24 = "API RP 2 SIM L2, L4";
        public const string API_RP_2_SIM_L2 = "API RP 2 SIM L2";
        public const string MIGAS_MINOR = "MIGAS: Minor Inspection";
        public const string MIGAS_MAJOR = "MIGAS: Major Inspection";
        public const string MIGAS_COMPLETE = "MIGAS: Complete Inspection";
        public static string[] GetInspectionLevels
        {
            get
            {
                return new[] {
                    API_RP_2_SIM_L234, API_RP_2_SIM_L2, API_RP_2_SIM_L23,API_RP_2_SIM_L24, MIGAS_COMPLETE, MIGAS_MAJOR, MIGAS_MINOR
                };
            }
        }


    }

    public class CraneInspectionActivity : InspectionActivities
    {
        public override InspectionActivities GetActivities(string level)
        {
            switch (level)
            {
                case "MI": return MI;
                case "PUI": return PUI;
                case "QI": return QI;
                case "AI" : return AI;
                case "PCI" : return PCI;
                case "FT" : return FT;
                default: return QI;
            }
        }
        #region Inspections

        private static string[] PreUseInspection
        {
            get
            {
                return new[]
                {
                    "Perform a walk-around visual examination of the crane boom and support structure to verify that no visible damage exists.",
                    "Check all fluid level of prime mover: 1) Engine oil, 2) Radiator coolant, 3) Hydraulic reservoir, 4) Diesel fuel reservoir, 5) Aux hydraulic reservoir.",
                    "Verify control mechanism including brakes and clutches for proper operation.",
                    "Visually check for hoist lubricant oil leakage. In hoists where a sight glass is provided, also check the fluid level.",
                    "Visually check for leakage or damage to the air and non-mechanical systems.",
                    "Check the following device for proper operation where applicable: 1) Boom hoist pawl, 2) Helicopter warning light, 3) crane hook latch, 4) boom hoist limit, 5) anti-two block device operation, 5) safe load indicators.",
                    "Verify the correct load-rating chart for the configuration in use is visible to the crane operator at the primary control station.",
                    "Visually check wire rope for evident deterioration and damage, or improper reeving.",
                    "Visually check for loose, missing or corroded bolts, pins, keeper or cotter pins.",
                    "Visually check rigging gear to be used, such as slings, sling hook and shackles.",
                    "Lubricate component and correct deficiencies as required based on the result of these inspection",
                };
            }
        }
        
        private static string[] QuarterlyInspection{
            get
            {
                return new[]
                {
                    "Boom should be inspection for bent chord member, missing or broken lacing and cracked welds on critical member. Boom Section end connection should be inspection for cracked welds, deformation and corrosion.",
                    "Check boom angle/radius indicator over full range for accuracy.",
                    "Sheave block should be inspected for wear, crack, and rope path alignment and bearing condition.",
                    "Check power plants for proper performance compliance with safety requirements.",
                    "Check bels and chains for proper adjustment.",
                    "Visually check crane hooks for deformation, and discard if deformation exceed those manufacture’s recommendations.",
                    "Inspect wire rope.",
                };
            }}

        private static string[] MonthlyInspection
        {
            get
            {
                return new[]
                {
                    "Further check all control mechanism for proper function, and contamination by foreign matter.",
                    "Check appropriate electrical apparatus for proper function.",
                    "Check boom hoist limit and anti-two block device are functioning properly. Care should be exercised to prevent damage to crane component.",
                    "Lubricate component and correct deficiencies as required based on the result of these inspection and document these inspection",
                };
            }
        }

        private static string[] AnnuallyInspection
        {
            get
            {
                return new[]
                {
                    "inspection of any other critical crane component and weight indicator system to verify their accuracy, where applicable: 1) Hoist assemblies, 2) Foundation, 3) Swing circle assembly, 4) Anti-two blocking system"
                };
            }
        }

        private static string[] PhysicalCraneInspection
        {
            get
            {
                return new[]
                {
                    @"Visual inspection structural:    
                    • Overall 
                    • Paint 
                    • Mast 
                    • Boom backstop
                    • Counterweight
                    • Pendant/links
                    • Sheaves block
                    • Bearing/Bushing
                    • boom lacing
                    • A-Frame
                    • Boom lattice/member",
                    @"Visual Inspection hydraulic and electrical component
                    • Hydraulic pumps
                    • Swing motor
                    • Main and aux. hoist motor
                    • Pump seals
                    • Motor seals
                    • Engine/panel
                    • All gauges on panel
                    • Alternator/generator charging
                    • Starter
                    • Swing light and alarm
                    • Electrical switches / fuses
                    • Engine / panel",
                    @"Visual inspection wire rope",
                    @"Visual inspection hook block and sheaves 
                    • Main and aux. hook block
                    • Safety latch
                    • Sheaves
                    • Socket/wedge/clips",
                    @"Visual inspection welding and bolting connection
                    • Boom lattice/member
                    • Swing circle assembly",
                    @"Visual Inspection Prime Mover     
                    • Belt
                    • Radiator
                    • Piping/hoses
                    • Batteries & water level
                    • Any leakage
                    • Engine
                    • Engine oil 
                    • Governor operation
                    • ESD System
                    • Gauges",
                    @"Visual inspection crane cabin and safety devices
                    • Safety glass/frame
                    • Seat and cushion
                    • Door/window
                    • Main hoist drum mirror
                    • Firefighting equipment
                    • Anti-two block
                    • Load indicator
                    • Angle indicator
                    • Load chart
                    • Swing alarm",
                    @"Non-destructive Test (NDT)
                    • Main block hook
                    • Aux block hook
                    • Boom lacing"
                };
            }
            
        }

        private static string[] FunctionalTestingInspection
        {
            get
            {
                return new[]
                {
                    "• Functional testing execution",
                    "• Post functional testing inspection"
                };
            }
        }

        
        

        #endregion

        private static List<string> GetArray(string[][] items)
        {
            var res = new List<string>();
            foreach (var item in items)
            {
                res.AddRange(item);
            }
            return res;
        }

        public static CraneInspectionActivity MI = new CraneInspectionActivity("MI", 
            GetArray(new []{PreUseInspection, MonthlyInspection}));
        public static CraneInspectionActivity PUI = new CraneInspectionActivity("PUI", 
            GetArray(new []{PreUseInspection})
        );
        public static CraneInspectionActivity QI = new CraneInspectionActivity("QI", 
            GetArray(new []{PreUseInspection, MonthlyInspection, QuarterlyInspection}) );
        public static CraneInspectionActivity AI = new CraneInspectionActivity("AI", 
            GetArray(new []{PreUseInspection, MonthlyInspection,QuarterlyInspection, AnnuallyInspection}));
        
        public static CraneInspectionActivity PCI = new CraneInspectionActivity("PCI", GetArray(new []{PhysicalCraneInspection}));
        public static CraneInspectionActivity FT = new CraneInspectionActivity("FT", GetArray(new []{FunctionalTestingInspection}));
        protected CraneInspectionActivity(string key, List<string> activities): base(key,activities.ToArray())
        {
        }

        public CraneInspectionActivity()
        {
            
        }

    }

    public class PlatformInspectionActivity : InspectionActivities
    {
        /// <summary>
        /// Get activities for a specific Platform Inspection Level.
        /// </summary>
        /// <param name="level">Inspection Level (e.g L1, L2, L3, L4).</param>
        /// <returns>An instance of PlatformInspectionActivity.</returns>
        public override InspectionActivities GetActivities(string level)
        {
            switch (level)
            {
                case "L1": return L1;
                case "L2": return L2;
                case "L3": return L3;
                case "L4" : return L4;
                default: return L1;
            }
        }
        // [Display(Name = "Level")]
        // public string Key { get; private set;}
        // public string[] Activities { get; private set; }
    
        public static PlatformInspectionActivity L1 = new PlatformInspectionActivity("L1", new[] {
                "Splash zone & above water visual survey of all structural members concentrating on condition of critical area",
                "Coating survey",
                "Corrosion survey",
                "CP Survey (e.g. drop cell)",
                "Damage survey",
                "Appurtenance and Personnel Safety Device Survey",
                "Conductor",
                "Risers",
                "Pipeline Flange Isolation",
                "Attachment Tie-down Points",
                "Escape Route",
                "Deck Elevation Survey",
                "Supplemental Survey",
            });

        public static PlatformInspectionActivity L2 = new PlatformInspectionActivity("L2", new[]{
                    "General visual inspection",
                    "CP Reading",
                    "MG Measurement",
                    "Scour survey",
                    "Damage survey",
                    "Debris survey",
                    "Riser/J-tubes/caisson",
                    "Anode survey",
                    "Corrosion survey",
                });
        
        public static PlatformInspectionActivity L3 = new PlatformInspectionActivity("L3", new[]
        {

    "Visual corrosion survey",
    "Flooded Member Detection (FMD)",
    "Close Visual Inspection (CVI) of weld/joint"

        });

        public static PlatformInspectionActivity L4 = new PlatformInspectionActivity("L4", new[]
        {

    "Wall Thickness measurement",
    "Weld/Joint NDT"

        });

        protected PlatformInspectionActivity(string key, string[] activities): base(key,activities)
        {
        }

        public PlatformInspectionActivity()
        {
            
        }
    }

}