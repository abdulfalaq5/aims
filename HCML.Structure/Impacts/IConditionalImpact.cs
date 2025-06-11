using System;
using System.Collections.Generic;

namespace HCML.Structure.Impacts
{
    public interface IConditionalImpact
    {
        string GetImpactCategory(decimal loss);
        Tuple<string, string> GetDetail(string val);
        Dictionary<string, Tuple<string, string>> ImpactDetails { get; }


    }
}