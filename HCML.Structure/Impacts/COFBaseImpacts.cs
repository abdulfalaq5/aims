using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public abstract class COFBaseImpacts
    {
        //public const string NotConsidered   = "Not Considered";
        // public const string Insignificant   = "Insignificant";
        // public const string Minor           = "Minor";
        // public const string Moderate        = "Moderate";
        // public const string Major           = "Major";
        // public const string Critical        = "Critical";
        // public const string Catastrophic    = "Catastrophic";

        // public int ImpactScore(string healthImpact)
        // {
        //     int score = 0;
        //     switch (healthImpact)
        //     {
        //         case COFCategory.Slight_Effect.Description:
        //             score = 1;
        //             break;
        //         case COFCategory.Minor_Effect.Description:
        //             score = 2;
        //             break;
        //         case COFCategory.Moderate_Effect.Description:
        //             score = 3;
        //             break;
        //         case COFCategory.Major_Effect.Description:
        //             score = 4;
        //             break;
        //         case COFCategory.Massive_Effect.Description:
        //             score = 5;
        //             break;
        //         // case Insignificant:
        //         //     score = 6;
        //         //     break;
        //         case COFCategory.No_Effect.Description:
        //             score = 0;
        //             break;
        //         default:
        //             break;
        //     }
        //     return score;
        // }

        public abstract Dictionary<string, Tuple<string, string>> ImpactDetails{get;}

        // {
        //     get
        //     {
        //         var data = new Dictionary<string, Tuple<string, int>>();
        //         data.Add(COFCategory.No_Effect.Description, Tuple.Create("Health is not considered", 0));
        //         data.Add(Insignificant, Tuple.Create(@"Workforce
        //             No significant impact impact on health and treatmet is very limited or not necessary

        //             Public
        //             No impact", 6));
        //         data.Add(Minor, Tuple.Create(@"Workforce Minor illness or effect with limited treatment (first aid) and/or limited functional impairment.
        //             Not affecting work performance or causing disability. OR

        //             Public
        //             No significant impacts on ability to function and medical treatment is limited or not necessary.
        //             ", 5));
        //         data.Add(Moderate, Tuple.Create(@"Workforce Mild to moderate illness or chronic/ accute adverse health effect requiring further medical treatment.
        //             Prolonged health impact affecting work performance
        //             (LTI). OR

        //             Public
        //             Illness or adverse health effects with moderate functional impairment requiring medical treatment.", 4));
        //         data.Add(Major, Tuple.Create(@"Workforce
        //             (1-5) Serious illness or severe exposure resulting in potential fatality or disability. OR

        //             Public Serious illness or chronic/ accute adverse health effect requiring further medical treatment.
        //             ", 3));
        //         data.Add(Critical, Tuple.Create(@"Workforce
        //             (6-30) Serious illness or severe exposure resulting in potential multiple fatalities. OR

        //             Public
        //             (1-5) Serious illness or severe exposure resulting in fatality or disablility", 2));
        //         data.Add(Catastrophic, Tuple.Create(@"Workforce (>30) Serious illness or severe exposure resulting in potential multiple fatalities. OR
        //             Public
        //             (>5) Serious illness or severe exposure resulting in fatality or disablility", 1));

        //         return data;
        //     }
        // }
        public Tuple<string, string> GetDetail(string val)
        {
            Tuple<string, string> result;
            if (ImpactDetails.TryGetValue(val, out result))
                return result;
            return null;
        }
        //public virtual string GetDescription(string val)
        //{
        //    return "base description";
        //}

        public virtual string GetImpactCategory(decimal loss)
        {
            throw new NotImplementedException();
        }
    }
}