using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public class PeopleImpacts : COFBaseImpacts, IConditionalImpact
    {

        private static readonly Tuple<string,string> Multiple_Fatalities = Tuple.Create("Multiple Fatalities","A");
        private static readonly Tuple<string,string> Single_Fatality = Tuple.Create("Single Fatality","B");
        private static readonly Tuple<string,string> Major_Injury = Tuple.Create("Major Injury","C");
        // private static readonly Tuple<string,char> Major_Injury = Tuple.Create("Major Injury",'D');
        private static readonly Tuple<string,string> Slight_Injury = Tuple.Create("Slight Injury","E");
        // private static readonly Tuple<string,char> No_Injury = Tuple.Create("No Injury",'F');



        internal PeopleImpacts()
        {
        }
        public override Dictionary<string, Tuple<string, string>> ImpactDetails{
            get{
                var data =  new Dictionary<string, Tuple<string, string>>();
                data.Add(Multiple_Fatalities.Item1, Tuple.Create("Manned > 1",Slight_Injury.Item2));
                data.Add(Single_Fatality.Item1, Tuple.Create("Manned = 1",Slight_Injury.Item2));
                data.Add(Slight_Injury.Item1, Tuple.Create("Unmanned",Slight_Injury.Item2));
                return data;
            }
        }

        public override string GetImpactCategory(decimal numberOfPeopleOnBoard){
            var res = Slight_Injury.Item1;
            if(numberOfPeopleOnBoard>1 )
                res=Multiple_Fatalities.Item1;
            else if(numberOfPeopleOnBoard == 1)
                res=Single_Fatality.Item1;

            return res;
        }

        public  Tuple<string,string> GetTupleImpactCategory(decimal numberOfPeopleOnBoard){
            var res = Slight_Injury.Item1;
            if(numberOfPeopleOnBoard>1 )
                res=Multiple_Fatalities.Item1;
            else if(numberOfPeopleOnBoard == 1)
                res=Single_Fatality.Item1;

            Tuple<string,string> tupval;

            var r = ImpactDetails.TryGetValue(res, out tupval);

            return tupval;
        }
    }
}