using HCML.Proto;
using System.Linq;
using System;

namespace HCML.Mechanical.Models
{
    public sealed class RcmMatrix
    {
        public static Matrix GetInterval(int pof, string cof)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == cof && d.POF == pof);
            if (x != null)
                return x;
            return Risk[0];
            //throw new System.NotImplementedException();
        }

        public static string CofRating(decimal TotalCof)
        {
            string res = "E";
            // COF 1: < 100,000 USD
            if (TotalCof < 100000M)
                res = "E";
            // COF 2: 100K to 1M USD
            else if (TotalCof >= 100000M && TotalCof < 1000000M)
                res = "D";
            // COF 3: 1M to 10M USD
            else if (TotalCof >= 1000000M && TotalCof < 10000000M)
                res = "C";
            // COF 4: 10M to 100M USD
            else if (TotalCof >= 10000000M && TotalCof < 100000000M)
                res = "B";
            // COF 5: > 100M USD
            else if (TotalCof >= 100000000M)
                res = "A";
            return res;
        }
        public static int PofCategory(decimal TotalPof)
        {
            int res = 0;
            if (TotalPof < 0.0001M)
                res = 1;
            else if (TotalPof >= 0.0001M && TotalPof < 0.001M)
                res = 2;
            else if (TotalPof >= 0.001M && TotalPof < 0.01M)
                res = 3;
            else if (TotalPof >= 0.01M && TotalPof < 0.1M)
                res = 4;
            else if (TotalPof >= 0.1M && TotalPof < 1)
                res = 5;
            return res;
        }
        public static Matrix GetMatrix(string lof, int sev)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == lof && d.POF == sev);
            if (x != null)
            {
                return x;
            }

            return Risk[0];
        }
        private static Matrix[] Risk = new Matrix[] {
            new Matrix("A",1,RiskRanking.Low), new Matrix("A",2,RiskRanking.Low), new Matrix("A",3,RiskRanking.Low), new Matrix("A",4,RiskRanking.Medium),new Matrix("A",5,RiskRanking.Medium),
            new Matrix("B",1,RiskRanking.Low), new Matrix("B",2,RiskRanking.Low), new Matrix("B",3,RiskRanking.Low), new Matrix("B",4,RiskRanking.Medium),new Matrix("B",5,RiskRanking.Medium),
            new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Low), new Matrix("C",3,RiskRanking.Medium), new Matrix("C",4,RiskRanking.Medium),new Matrix("C",5,RiskRanking.High),
            new Matrix("D",1,RiskRanking.Low), new Matrix("D",2,RiskRanking.Medium), new Matrix("D",3,RiskRanking.Medium), new Matrix("D",4,RiskRanking.High),new Matrix("D",5,RiskRanking.High),
            new Matrix("E",1,RiskRanking.Low), new Matrix("E",2,RiskRanking.Medium), new Matrix("E",3,RiskRanking.High), new Matrix("E",4,RiskRanking.High),new Matrix("E",5,RiskRanking.High),
        };
    }

    
}