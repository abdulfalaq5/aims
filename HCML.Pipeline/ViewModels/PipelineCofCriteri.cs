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
{"Slight Damage (<$10.000 & No disruption to operations)",  'E' },
{"Minor Damage (<$100.000 & brief disruption)",'D'},
{"Local Damage (<$500.000 & partial shut down)",'C' },
{"Major Damage (<$10.000.000 & partial operation loss)",'B' },
{" Extensive Damage(>$10.000.000 & substantial operational loss)",'A' }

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
