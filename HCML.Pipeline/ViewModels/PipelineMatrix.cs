using HCML.Proto;
using System.Linq;

namespace HCML.Pipeline.ViewModels
{
    public sealed class PipelineMatrix
    {
        public static Matrix GetInterval(int pof, string cof)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == cof && d.POF == pof);
            if (x != null)
                return x;
            return Risk[0];
            //throw new System.NotImplementedException();
        }

        public static Matrix GetMatrix(int pofCategory, string cofCategory)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == cofCategory && d.POF == pofCategory);
            if (x != null)
                return x;
            return Risk[0];
        }
        private static Matrix[] Risk = new Matrix[] {
            new Matrix("E",1,RiskRanking.Low), new Matrix("E",2,RiskRanking.Low), new Matrix("E",3,RiskRanking.Low), new Matrix("E",4,RiskRanking.Medium),new Matrix("E",5,RiskRanking.Medium),
            new Matrix("D",1,RiskRanking.Low), new Matrix("D",2,RiskRanking.Medium), new Matrix("D",3,RiskRanking.Medium), new Matrix("D",4,RiskRanking.Medium),new Matrix("D",5,RiskRanking.High),
            new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Medium), new Matrix("C",3,RiskRanking.High), new Matrix("C",4,RiskRanking.High),new Matrix("C",5,RiskRanking.High),
            new Matrix("B",1,RiskRanking.Medium), new Matrix("B",2,RiskRanking.Medium), new Matrix("B",3,RiskRanking.High), new Matrix("B",4,RiskRanking.Intolerable),new Matrix("B",5,RiskRanking.Intolerable),
            new Matrix("A",1,RiskRanking.Medium), new Matrix("A",2,RiskRanking.High), new Matrix("A",3,RiskRanking.High), new Matrix("A",4,RiskRanking.Intolerable),new Matrix("A",5,RiskRanking.Intolerable),

            };
    }
}
