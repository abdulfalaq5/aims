using System.Collections.Generic;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineCofCriteria{
        
        #region CONSEQUENCE OF FAILURE

        public static Dictionary<string, int> People
        {
            get
            {
                return new Dictionary<string, int>()
                {
{"Slight injury/ Slight health effect" , 1},
{"Minor injury/ Minor health effect"   , 2},
{"Major injury/ Major health effect"   , 3},
{"Single fatality/ Permanent total disability to single fatality" , 4 },
{"Multiple fatalities", 5 }

                };
            }
        }

        public static Dictionary<string, int> Asset_Production
        {
            get
            {
                return new Dictionary<string, int>() {
{"Slight Damage (<100K USD)",  1 },
{"Minor Damage (100K to 1M USD)", 2},
{"Local Damage (1M to 10M USD)", 3 },
{"Major Damage (10M to 100M USD)", 4 },
{"Extensive Damage (>100M USD)", 5 }

    };
            }
        }

        public static Dictionary<string, int> Environment
        {
            get
            {
                return new Dictionary<string, int>
                {
{"Slight Effect (within fence, no exceedance)", 1 },
{"Minor Effect (temporary contamination/ single exceedance)", 2},
{"Local Effect (recoverable environmental loss/ repeated exceedance)", 3},
{"Major Effect (severe damage recoverable/ extended exceedance)", 4},
{"Masive Effect (widespeed, chronic effects/ constant high exceedance)", 5}

                };
            }
        }
        public static Dictionary<string, int> Reputation
        {
            get
            {
                return new Dictionary<string, int>
                {
{"Slight Impact (Public awareness)",            1},
{"Limited Impact (local public/media)",             2},
{"Considerable Impact(region/ state public/ media)", 3},
{"National Impact(extensive adverse media)",        4},
{"International Impact(extensive adverse media)",   5}

                };
            }
        }
        #endregion
    
    }
}
