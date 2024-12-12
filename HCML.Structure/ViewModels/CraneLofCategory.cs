using System.Collections.Generic;

namespace HCML.Structure.ViewModels
{
    public class CraneLofCategory
    {
        public const string HighlyRobust = "Highly Robust";
        public const string Robust = "Robust";
        public const string ModeratelyRobust = "Moderately Robust";
        public const string MinimallyRobust = "Minimally Robust";
        public const string NonRobust = "Non-Robust";
        
        public static Dictionary<string, int> TypeOfInstallation
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Remote platform",1},
                    {"Unmanned platform",3},
                    {"Manned Platform",5}
                };
            }
        }

        public static Dictionary<bool, int> HazardousInventory
        {
            get
            {
                return new Dictionary<bool, int>()
                {
                    {true, 1}, {false, 5}
                };
            }
        }

        public static Dictionary<string, int> WallThickness
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Not applicable",0},
                    {"No thinning",	1},
                    {"Ratio of measured / design wall thickness <= 0.9",	2},
                    {"0.9 < Ratio of measured / design wall thickness <= 0.8",	3},
                    {"0.8 < Ratio of measured / design wall thickness <= 0.7",	4},
                    {"Ratio of measured / design wall thickness < 0.7",	5}
                };
            }
        }
        
        public static Dictionary<string, int> Condition
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Critical items originally in good condition based on inspection",	1},
                    {"Critical items have been replaced and in good condition based on inspection",	2},
                    {"Critical items originally in good condition based on visual inspection, need recoating",	3},
                    {"Critical items have been replaced and in good condition based on inspection, need re-coating",	4},
                    {"There are anomaly / unaccepted found to critical crane component",	5},

                };
            }
        }

        public static Dictionary<string, int> CraneCapacity
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Original as manufactured with design verification test", 1},
                    {"Original as manufactured without design Verification test", 2},
                    {"Rerated with design verification test", 3},
                    {"Rerated without design verification test", 4},
                    {"No data", 5}
                };
            }
        }

        public static Dictionary<string, int> DynamicCoeficient
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Dynamic coefficient offboard lift >= 3.0",	1},
                    {"Dynamic coefficient offboard lift 2.5 - 3.0",	2},
                    {"Dynamic coefficient offboard lift 2.0 - 2.5",	3},
                    {"Dynamic coefficient offboard lift 2.0",	4},
                    {"No data",	5}
                };
            }
        }

        public static Dictionary<string, int> EnvironmentalData
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"as manufactured data > actual site condition data",	1},
                    {"as manufactured data < actual site condition data",	2},
                    {"Rerated data > actual site condition data",	3},
                    {"Rerated data = actual site condition data",	4},
                    {"No data",	5},

                };
            }
        }

        public static Dictionary<string, int> FatiqueDamage
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Fatigue Damage < 20%",	1},
                    {"Fatigue Damage 20% - 40%",	2},
                    {"Fatigue Damage 40% - 60%",	3},
                    {"Fatigue Damage 60% - 80%",	4},
                    {"Fatigue Damage > 80%",	5},

                };
            }
        }

        public static Dictionary<string, int> SeismicZone
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"< 0.03 g or non-seismic zone",	1},
                    {"0.03 – 0.10 g",	2},
                    {"0.11 – 0.25 g",	3},
                    {"0.26 – 0.40 g",	4},
                    {"> 0.40 g or not seismically designed",	5},

                };
            }
        }
        
        

      
    }
}