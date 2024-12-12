using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public class BusinessReputationImpacts : COFBaseImpacts, IConditionalImpact
    {

        public static readonly Tuple<string,string> International_Impact = Tuple.Create(@"International Impact","A");
        public static readonly Tuple<string,string> National_Impact = Tuple.Create(@"National Impact","B");
        public static readonly Tuple<string,string> Considerable_Impact = Tuple.Create(@"Considerable Impact","C");
        public static readonly Tuple<string,string> Limited_Effect = Tuple.Create(@"Limited Effect","D");
        public static readonly Tuple<string,string> Slight_Efect = Tuple.Create(@"Slight Efect","E");
        // public static readonly Tuple<string,char> No_Impact = Tuple.Create(@"No Impact",'F');

        internal BusinessReputationImpacts()
        {

        }

        public static string[] GetBusinessReputationImpacts
        {
            get
            {
                return new[]
                {
                    International_Impact.Item1,
                    National_Impact.Item1,
                    Considerable_Impact.Item1,
                    Limited_Effect.Item1,
                    Slight_Efect.Item1,
                    // No_Impact.Item1
                    //NotConsidered,  Insignificant, Minor,Moderate,Major,Critical,Catastrophic
                };
            }
        }

        public  override Dictionary<string, Tuple<string, string>> ImpactDetails
        {
            get
            {
                var data = new Dictionary<string, Tuple<string, string>>();
                // data.Add(No_Impact.Item1, Tuple.Create(@"No Public Awareness", No_Impact.Item2));
                data.Add(Slight_Efect.Item1, Tuple.Create(@"Public Awareness", Slight_Efect.Item2));
                data.Add(Limited_Effect.Item1, Tuple.Create(@"Local Public/ Media", Limited_Effect.Item2));
                data.Add(Considerable_Impact.Item1, Tuple.Create(@"Regional/ State Public/ Media", Considerable_Impact.Item2));

                data.Add(National_Impact.Item1, Tuple.Create(@"Extensive Adverse Media", National_Impact.Item2));
                data.Add(International_Impact.Item1, Tuple.Create(@"Extensive Adverse Media", International_Impact.Item2));

                return data;
            }
        }


    }
}