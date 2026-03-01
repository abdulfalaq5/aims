using HCML.Proto;
using System.Linq;

namespace HCML.Pipeline.ViewModels
{
    public sealed class PipelineMatrix
    {
        public static Matrix GetInterval(string pof, int cof)
        {
            Matrix x = Interval.FirstOrDefault(d => d.COF == pof && d.POF == cof);
            if (x != null)
                return x;
            return Interval[0];
        }

        public static Matrix GetMatrix(string pofCategory, int cofCategory)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == pofCategory && d.POF == cofCategory);
            if (x != null)
                return x;
            return Risk[0];
        }
        // HCML Risk Matrix baru berdasarkan gambar:
        // Severity (1-5) x Likelihood (A-E, dengan A=Frequent, E=Remote)
        // Risk Level: 1 (Low/Green), 2 (Medium/Yellow), 3 (High/Red)
        private static Matrix[] Risk = new Matrix[] {
            new Matrix("A",1,RiskRanking.Low), new Matrix("A",2,RiskRanking.Low), new Matrix("A",3,RiskRanking.Low), new Matrix("A",4,RiskRanking.Medium),new Matrix("A",5,RiskRanking.Medium),
            new Matrix("B",1,RiskRanking.Low), new Matrix("B",2,RiskRanking.Low), new Matrix("B",3,RiskRanking.Low), new Matrix("B",4,RiskRanking.Medium),new Matrix("B",5,RiskRanking.Medium),
            new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Low), new Matrix("C",3,RiskRanking.Medium), new Matrix("C",4,RiskRanking.Medium),new Matrix("C",5,RiskRanking.High),
            new Matrix("D",1,RiskRanking.Low), new Matrix("D",2,RiskRanking.Medium), new Matrix("D",3,RiskRanking.Medium), new Matrix("D",4,RiskRanking.High),new Matrix("D",5,RiskRanking.High),
            new Matrix("E",1,RiskRanking.Low), new Matrix("E",2,RiskRanking.Medium), new Matrix("E",3,RiskRanking.High), new Matrix("E",4,RiskRanking.High),new Matrix("E",5,RiskRanking.High),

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
