using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public class FatiqueLife
    {
        public const string NoCrackFound = "No Crack found";
        public const string CrackFound = "Crack found";

    }
    public class ProductionLossImpacts : COFBaseImpacts, IConditionalImpact
    {
        private static readonly Tuple<string, string> Extensive_Damage = Tuple.Create("Extensive Damage","A");
        private static readonly Tuple<string, string> Major_Damage = Tuple.Create("Major Damage","B");
        private static readonly Tuple<string, string> Local_Damage = Tuple.Create("Local Damage","C");
        private static readonly Tuple<string, string> Minor_Damage = Tuple.Create("Minor Damage","D");
        private static readonly Tuple<string, string> Slight_Damage = Tuple.Create("Slight Damage","E");
        // private static readonly Tuple<string, char> No_Damage = Tuple.Create("No Damage",'F');

        internal ProductionLossImpacts()
        {

        }
        public static string[] GetProductionLossImpacts
        {
            get
            {
                return new []
                {
                    Extensive_Damage.Item1,
                    Major_Damage.Item1,
                    Local_Damage.Item1,
                    Minor_Damage.Item1,
                    Slight_Damage.Item1,
                    // No_Damage.Item1
                };
            }
        }

        public override Dictionary<string, Tuple<string, string>> ImpactDetails
        {
            get
            {
                var data = new Dictionary<string, Tuple<string, string>>();
                data.Add(Extensive_Damage.Item1, Tuple.Create("Asset/Production loss more than 10,000,000 USD", Extensive_Damage.Item2));
                data.Add(Major_Damage.Item1, Tuple.Create("Asset/Production loss 500,000 to 10,000,000 USD", Major_Damage.Item2));
                data.Add(Local_Damage.Item1, Tuple.Create("Asset/Production loss 100,000 to 500,000 USD", Local_Damage.Item2));
                data.Add(Minor_Damage.Item1, Tuple.Create("Asset/Production loss 10,000 to 100,000 USD", Minor_Damage.Item2));
                data.Add(Slight_Damage.Item1, Tuple.Create("Asset/Production loss 1 to 10,000 USD", Slight_Damage.Item2));
                // data.Add(No_Damage.Item1, Tuple.Create("Asset/Production loss 0 USD", No_Damage.Item2));

                return data;
            }
        }


        public override string GetImpactCategory(decimal productionloss)
        {
            var cat = Minor_Damage.Item1;
            if (productionloss > 10000000)
                cat = Extensive_Damage.Item1;
            else if (productionloss > 500000 && productionloss <= 10000000)
                cat = Major_Damage.Item1;
            else if (productionloss > 100000 && productionloss <= 500000)
                cat = Local_Damage.Item1;
            else if (productionloss > 10000 && productionloss <= 100000)
                cat = Minor_Damage.Item1;
            else if (productionloss >= 0 && productionloss <= 10000)
                cat = Slight_Damage.Item1;
            // else if (productionloss < 0)
            //     cat = No_Damage.Item1;
            return cat;
        }
    }
}