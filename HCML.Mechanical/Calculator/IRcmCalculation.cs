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
        string RPN(int occurence, int Detectability, int severity);
    }

    public class RcmCalculation : IRcmCalculation
    {
        public RcmCalculation(RCMAssetViewModel rcmAsset)
        {
            RCMAsset = rcmAsset;
        }
        public RCMAssetViewModel RCMAsset { get; private set; }

        public string RPN(int occurence, int detecttability, int severity)
        {
            int _lofNumber = occurence * detecttability;
            string lof = string.Empty;
            if (_lofNumber >= 1 && _lofNumber <= 20)
                lof = "A";
            else if (_lofNumber >= 21 && _lofNumber <= 40)
                lof = "B";
            else if (_lofNumber >= 41 && _lofNumber <= 60)
                lof = "C";
            else if (_lofNumber >= 61 && _lofNumber <= 80)
                lof = "D";
            else if (_lofNumber >= 81 && _lofNumber <= 100)
                lof = "E";

            int cofSev = 0 ;
            if (severity >= 1 && severity <= 2)
                cofSev = 1;
            else if (severity >= 3 && severity <= 4)
                cofSev = 2;
            else if (severity >= 5 && severity <= 6)
                cofSev = 3;
            else if (severity >= 7 && severity <= 8)
                cofSev = 4;
            else if (severity >= 9 && severity <= 10)
                cofSev = 5;
string rpni = $"{cofSev},{lof}";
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