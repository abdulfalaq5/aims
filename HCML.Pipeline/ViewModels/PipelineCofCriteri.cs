using System.Collections.Generic;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineCofCriteria{
        
        #region CONSEQUENCE OF FAILURE

        public static Dictionary<string, char> People
        {
            get
            {
                return new Dictionary<string, char>()
                {
{"Slight injury/ Slight health effect" ,'E'},
{"Minor injury/ Minor health effect"   ,'D'},
{"Major injury/ Major health effect"   ,'C'},
{"Single fatality/ Permanent total disability to single fatality" , 'B' },
{"Multiple fatalities", 'A' }

                };
            }
        }

        public static Dictionary<string, char> Asset_Production
        {
            get
            {
                return new Dictionary<string, char>() {
{"Slight Damage (<100K USD)",  'E' },
{"Minor Damage (100K to 1M USD)",'D'},
{"Local Damage (1M to 10M USD)",'C' },
{"Major Damage (10M to 100M USD)",'B' },
{"Extensive Damage (>100M USD)",'A' }

    };
            }
        }

        public static Dictionary<string, char> Environment
        {
            get
            {
                return new Dictionary<string, char>
                {
{"Slight Effect (within fence, no exceedance)",'E' },
{"Minor Effect (temporary contamination/ single exceedance)",'D'},
{"Local Effect (recoverable environmental loss/ repeated exceedance)",'C'},
{"Major Effect (severe damage recoverable/ extended exceedance)",'B'},
{"Masive Effect (widespeed, chronic effects/ constant high exceedance)",'A'}

                };
            }
        }
        public static Dictionary<string, char> Reputation
        {
            get
            {
                return new Dictionary<string, char>
                {
{"Slight Impact (Public awareness)",            'E'},
{"Limited Impact (local public/media)",             'D'},
{"Considerable Impact(region/ state public/ media)",'C'},
{"National Impact(extensive adverse media)",        'B'},
{"International Impact(extensive adverse media)",   'A'}

                };
            }
        }
        #endregion
    
    }
}
