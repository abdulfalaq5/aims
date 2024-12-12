using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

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
            int lof = 0;
            if (_lofNumber >= 1 && _lofNumber <= 20)
                lof = 1;
            else if (_lofNumber >= 21 && _lofNumber <= 40)
                lof = 2;
            else if (_lofNumber >= 41 && _lofNumber <= 60)
                lof = 3;
            else if (_lofNumber >= 61 && _lofNumber <= 80)
                lof = 4;
            else if (_lofNumber >= 81 && _lofNumber <= 100)
                lof = 5;

            string cofSev = string.Empty;
            if (severity >= 1 && severity <= 2)
                cofSev = "E";
            else if (severity >= 3 && severity <= 4)
                cofSev = "D";
            else if (severity >= 5 && severity <= 6)
                cofSev = "C";
            else if (severity >= 7 && severity <= 8)
                cofSev = "B";
            else if (severity >= 9 && severity <= 10)
                cofSev = "A";

            string rpni = $"{cofSev},{lof}";
            RCMAsset.RPNi = rpni;
            RCMAsset.SetMatrix(RcmMatrix.GetMatrix(lof, cofSev));

            return rpni;
        }
    }
}