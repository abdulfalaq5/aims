using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;
using System;

namespace HCML.Mechanical.Calculator
{
    public interface IRcmCalculation
    {
        RCMAssetViewModel RCMAsset { get; }

        /// <summary>
        /// Calculate RPN based on Occurence, Detectability and Severity.
        /// </summary>
        /// <param name="occurence">occurrence value</param>
        /// <param name="Detectability">detectability value</param>
        /// <param name="severity">severity value</param>
        /// <returns>RPN value to map with matrix</returns>
        string RPN(int occurence, int severity);
    }

    public class RcmCalculation : IRcmCalculation
    {
        public RcmCalculation(RCMAssetViewModel rcmAsset)
        {
            RCMAsset = rcmAsset;
        }
        public RCMAssetViewModel RCMAsset { get; private set; }

        public string RPN(int occurence, int severity)
        {
            int _lofNumber = occurence;
            string lof = string.Empty;
            if (_lofNumber == 1)
                lof = "A";
            else if (_lofNumber == 2)
                lof = "B";
            else if (_lofNumber == 3)
                lof = "C";
            else if (_lofNumber == 4)
                lof = "D";
            else if (_lofNumber >= 5)
                lof = "E";

            int cofSev = severity;
            string rpni = $"{lof},{cofSev}";
            RCMAsset.RPNi = rpni;

            var matrix = RcmMatrix.GetMatrix(lof, cofSev); // 1x saja

Console.WriteLine($"[DEBUG] Matrix found: LOF={lof}");
Console.WriteLine($"[DEBUG] Matrix found: cofSev={cofSev}");

Console.WriteLine($"[DEBUG] Matrix found: COF={matrix.COF}, POF={matrix.POF}, Rank={matrix.Ranking?.Rank}, Code={matrix.Ranking?.Code}, IntValue={matrix.IntValue}");

            RCMAsset.SetMatrix(RcmMatrix.GetMatrix(lof, cofSev));


            return rpni;
        }
    }
}