using HCML.Structure.ViewModels;
using System;

namespace HCML.Structure.Calculators
{
    public interface ICraneCofCriteria
    {
        Tuple<string, string> AssetProduction { get; }
        Tuple<string, string> Environment { get; }
        Tuple<string, string> People { get; }
        Tuple<string, string> Reputation { get; }

        CraneMethodologyScoreViewModel Score { get;}
    }
}