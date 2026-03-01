using HCML.Proto;
using System.Linq;

namespace HCML.Mechanical.Models
{
    public sealed class MechanicalMatrix
    {

        public static Matrix GetInterval(int pof, string cof)
        {
            Matrix x = Interval.FirstOrDefault(d => d.COF == cof && d.POF == pof);
            if (x != null)
                return x;
            return Interval[0];
        }

        /// <summary>
        /// Maps total COF (USD) to a consequence letter A-E, used in data-coords:
        ///   E = COF row 1  ( &lt;100K USD )
        ///   D = COF row 2  ( 100K – 1M USD )
        ///   C = COF row 3  ( 1M  – 10M USD )
        ///   B = COF row 4  ( 10M – 100M USD )
        ///   A = COF row 5  ( &gt;100M USD )
        /// </summary>
        public static string CofRating(decimal TotalCof)
        {
            // COF 1: < 100,000 USD
            if (TotalCof < 100000M)      return "E";
            // COF 2: 100K to 1M USD
            if (TotalCof < 1000000M)     return "D";
            // COF 3: 1M to 10M USD
            if (TotalCof < 10000000M)    return "C";
            // COF 4: 10M to 100M USD
            if (TotalCof < 100000000M)   return "B";
            // COF 5: > 100M USD
            return "A";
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

        /// <summary>
        /// Look up risk ranking.
        /// pofCategory = POF number 1-5 (maps to matrix columns A=1, B=2, C=3, D=4, E=5)
        /// cofCategory = COF letter A-E  (maps to matrix rows: E=row1/lowest ... A=row5/highest)
        /// </summary>
        public static Matrix GetMatrix(int pofCategory, string cofCategory)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == cofCategory && d.POF == pofCategory);
            if (x != null)
                return x;
            return Risk[0];
        }

        // Risk matrix: Matrix(cofLetter, pofNum, ranking)
        //   Matrix.COF  = COF row letter (E=row1, D=row2, C=row3, B=row4, A=row5)
        //   Matrix.POF  = POF column number (1=colA, 2=colB, 3=colC, 4=colD, 5=colE)
        // data-coords in view = "{pofNum}_{cofLetter}"
        private static Matrix[] Risk = new Matrix[]
        {
            // COF row E (consequence 1 = lowest)
            new Matrix("E",1,RiskRanking.Low),   new Matrix("E",2,RiskRanking.Low),    new Matrix("E",3,RiskRanking.Low),    new Matrix("E",4,RiskRanking.Medium), new Matrix("E",5,RiskRanking.Medium),
            // COF row D (consequence 2)
            new Matrix("D",1,RiskRanking.Low),   new Matrix("D",2,RiskRanking.Low),    new Matrix("D",3,RiskRanking.Low),    new Matrix("D",4,RiskRanking.Medium), new Matrix("D",5,RiskRanking.Medium),
            // COF row C (consequence 3)
            new Matrix("C",1,RiskRanking.Low),   new Matrix("C",2,RiskRanking.Low),    new Matrix("C",3,RiskRanking.Medium), new Matrix("C",4,RiskRanking.Medium), new Matrix("C",5,RiskRanking.High),
            // COF row B (consequence 4)
            new Matrix("B",1,RiskRanking.Low),   new Matrix("B",2,RiskRanking.Medium), new Matrix("B",3,RiskRanking.Medium), new Matrix("B",4,RiskRanking.High),   new Matrix("B",5,RiskRanking.High),
            // COF row A (consequence 5 = highest)
            new Matrix("A",1,RiskRanking.Low),   new Matrix("A",2,RiskRanking.Medium), new Matrix("A",3,RiskRanking.High),   new Matrix("A",4,RiskRanking.High),   new Matrix("A",5,RiskRanking.High),
        };

        // HCML Interval Matrix (Years) sesuai RBUI Methodology 2025
        private static Matrix[] Interval = new Matrix[]
        {
            new Matrix("E",1,"10"),new Matrix("E",2,"10"),new Matrix("E",3,"9"),new Matrix("E",4,"8"),new Matrix("E",5,"7"),
            new Matrix("D",1,"10"),new Matrix("D",2,"9"),new Matrix("D",3,"8"),new Matrix("D",4,"7"),new Matrix("D",5,"6"),
            new Matrix("C",1,"9"),new Matrix("C",2,"8"),new Matrix("C",3,"7"),new Matrix("C",4,"6"),new Matrix("C",5,"5"),
            new Matrix("B",1,"8"),new Matrix("B",2,"7"),new Matrix("B",3,"6"),new Matrix("B",4,"5"),new Matrix("B",5,"4"),
            new Matrix("A",1,"7"),new Matrix("A",2,"6"),new Matrix("A",3,"5"),new Matrix("A",4,"4"),new Matrix("A",5,"3"),
        };
    }
}