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
{"Slight injury/ Slight health effect" , 'A'},
{"Minor injury/ Minor health effect"   , 'B'},
{"Major injury/ Major health effect"   , 'C'},
{"Single fatality/ Permanent total disability to single fatality" , 'D' },
{"Multiple fatalities", 'E' }

                };
            }
        }

        public static Dictionary<string, char> Asset_Production
        {
            get
            {
                return new Dictionary<string, char>() {
{"Slight Damage (<100K USD)",  'A' },
{"Minor Damage (100K to 1M USD)", 'B'},
{"Local Damage (1M to 10M USD)", 'C' },
{"Major Damage (10M to 100M USD)", 'D' },
{"Extensive Damage (>100M USD)", 'E' }

    };
            }
        }

        public static Dictionary<string, char> Environment
        {
            get
            {
                return new Dictionary<string, char>
                {
{"Slight Effect (within fence, no exceedance)", 'A' },
{"Minor Effect (temporary contamination/ single exceedance)", 'B'},
{"Local Effect (recoverable environmental loss/ repeated exceedance)", 'C'},
{"Major Effect (severe damage recoverable/ extended exceedance)", 'D'},
{"Masive Effect (widespeed, chronic effects/ constant high exceedance)", 'E'}

                };
            }
        }
        public static Dictionary<string, char> Reputation
        {
            get
            {
                return new Dictionary<string, char>
                {
{"Slight Impact (Public awareness)",            'A'},
{"Limited Impact (local public/media)",         'B'},
{"Considerable Impact(region/ state public/ media)", 'C'},
{"National Impact(extensive adverse media)",    'D'},
{"International Impact(extensive adverse media)", 'E'}

                };
            }
        }
        #endregion
    
    }
}
