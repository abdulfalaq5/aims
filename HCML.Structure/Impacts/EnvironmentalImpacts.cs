using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public class EnvironmentalImpacts : COFBaseImpacts,IConditionalImpact
    {
        internal EnvironmentalImpacts()
        {

        }
private static readonly Tuple<string,string> Massive_Effect=Tuple.Create("Massive Effect","A"	);
private static readonly Tuple<string,string> Major_Effect=Tuple.Create("Major Effect","B");
private static readonly Tuple<string,string> Local_Effect=Tuple.Create("Local Effect","C");
private static readonly Tuple<string,string> Minor_Effect=Tuple.Create("Minor Effect", "D");
private static readonly Tuple<string,string> Slight_Effect=Tuple.Create("Slight Effect","E");
// private static readonly Tuple<string,char> No_Effect=Tuple.Create("No Effect",'F');

        public static string[] GetEnvironmentalImpacts
        {
            get
            {
                return new []
                {
                    Massive_Effect.Item1,
                    Major_Effect.Item1,
                    Local_Effect.Item1,
                    Minor_Effect.Item1,
                    Slight_Effect.Item1,
                    // No_Effect.Item1
                };
            }
        }
        public override Dictionary<string, Tuple<string, string>> ImpactDetails
        {
            get
            {
                var data = new Dictionary<string, Tuple<string, string>>();
                data.Add(Massive_Effect.Item1  , Tuple.Create(@"Oil spills more than 5.000 BBLs", Massive_Effect.Item2));
                data.Add(Major_Effect.Item1  , Tuple.Create(@"Oil spills 2.500 to 5.000 BBLs",  Major_Effect.Item2));
                data.Add(Local_Effect.Item1  , Tuple.Create(@"Oil spills 1.000 to 2.500 BBLs",  Local_Effect.Item2));
                data.Add(Minor_Effect.Item1  , Tuple.Create(@"Oil spills 100 to 1.000 BBLs",  Minor_Effect.Item2));
                data.Add(Slight_Effect.Item1  , Tuple.Create(@"Oil spills 1 to 100 BBLs",  Slight_Effect.Item2));
                // data.Add(No_Effect.Item1  , Tuple.Create(@"Oil spills 0 BBLs",  No_Effect.Item2));
                return data;
            }
        }
        public override string GetImpactCategory(decimal totalOilspill)
        {
            var cat = Local_Effect.Item1;
            if (totalOilspill > 5000)
                cat = Massive_Effect.Item1;
            else if (totalOilspill > 2500 && totalOilspill <= 5000)
                cat = Major_Effect.Item1;
            else if (totalOilspill > 1000 && totalOilspill <= 2500)
                cat = Local_Effect.Item1;
            else if (totalOilspill > 100 && totalOilspill <= 1000)
                cat = Minor_Effect.Item1;
            else if (totalOilspill >= 0 && totalOilspill <= 100)
                cat = Slight_Effect.Item1;
            // else if (totalOilspill >= 0 && totalOilspill < 1)
            //     cat = No_Effect.Item1;
            // else if(totalOilspill<=0)
            //     cat=No_Effect.Item1;
            return cat;
        }
    }
}