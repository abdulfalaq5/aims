using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HCML.Pipeline.Models
{
    public class PipeLineDropdownList
    {

        public static Dictionary<string, int> AboveGroundFacility{
            get{
                return new Dictionary<string, int>{
{"No aboveground facilities",1},
{"Aboveground facilities inside fences/plant area, with warning signs (i.e. hazards, no trespassing)",2},
{"Aboveground facilities > 15 m from roads and separated by structures",3},
{"Aboveground facilities, near roads, separated by trees, wall, other structures, or ditch",4},
{"Aboveground facilities near roads and/or easy to reach by public",5},

                };
            }
        }


        public static ReadOnlyCollection<string> InternalCorrosionPrevention
        {
            get
            {
                return new ReadOnlyCollection<string>( new[] { "Not needed", "Use of internal coating or inhibitor injection", "No internal corrosion prevention" });
            }
        }
        public static ReadOnlyCollection<string> CathodicProtectionSystem
        {
            get
            {
                return new ReadOnlyCollection<string>(new[] { "Impressed Current", "Sacrificial Anode" });
            }
        }
        public static ReadOnlyCollection<PipelineType>  PipelineTypes
        {
            get
            {
                return new ReadOnlyCollection<PipelineType>(new[] { PipelineType.OffShore, PipelineType.OnShore, PipelineType.Riser });
            }
        }

        public static Dictionary<string, decimal> MaterialGrade
        {
            get
            {
                return new Dictionary<string, decimal>()
                {
                    {"",0 },
                    {"API 5L Gr A25",  25400 },
                    {"API 5L Gr A25P",  25400},
                    {"API 5L Gr A",  30500},
                    {"API 5L Gr B",  35500},
                    {"API 5L Gr X42",  42100},
                    {"API 5L Gr X46",  46400},
                    {"API 5L Gr X52",  52200},
                    {"API 5L Gr X56",  56600},
                    {"API 5L Gr X60",  60200},
                    {"API 5L Gr X65",  65300},
                    { "API 5L Gr X70",  70300}

                };
            }
        }

    }
}
