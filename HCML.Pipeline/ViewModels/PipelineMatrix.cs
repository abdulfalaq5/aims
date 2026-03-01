using HCML.Proto;
using System.Linq;

namespace HCML.Pipeline.ViewModels
{
    public sealed class PipelineMatrix
    {
        public static Matrix GetInterval(string pof, int cof)
        {
            Matrix x = Risk.FirstOrDefault(d => d.COF == pof && d.POF == cof);
            if (x != null)
                return x;
            return Risk[0];
            //throw new System.NotImplementedException();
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
            // E (Remote) - semua severity = Risk Level 1
            new Matrix("E",1,RiskRanking.Low), new Matrix("E",2,RiskRanking.Low), new Matrix("E",3,RiskRanking.Low), new Matrix("E",4,RiskRanking.Low),new Matrix("E",5,RiskRanking.Low),
            // D (Unlikely) - severity 1-3 = Risk Level 1, severity 4-5 = Risk Level 2
            new Matrix("D",1,RiskRanking.Low), new Matrix("D",2,RiskRanking.Low), new Matrix("D",3,RiskRanking.Low), new Matrix("D",4,RiskRanking.Medium),new Matrix("D",5,RiskRanking.Medium),
            // C (Possible) - severity 1 = Risk Level 1, severity 2-3 = Risk Level 2, severity 4-5 = Risk Level 3
            new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Medium), new Matrix("C",3,RiskRanking.Medium), new Matrix("C",4,RiskRanking.High),new Matrix("C",5,RiskRanking.High),
            // B (Probable) - severity 1 = Risk Level 1, severity 2-3 = Risk Level 2, severity 4-5 = Risk Level 3
            new Matrix("B",1,RiskRanking.Low), new Matrix("B",2,RiskRanking.Medium), new Matrix("B",3,RiskRanking.Medium), new Matrix("B",4,RiskRanking.High),new Matrix("B",5,RiskRanking.High),
            // A (Frequent) - semua severity = Risk Level 3
            new Matrix("A",1,RiskRanking.High), new Matrix("A",2,RiskRanking.High), new Matrix("A",3,RiskRanking.High), new Matrix("A",4,RiskRanking.High),new Matrix("A",5,RiskRanking.High),

            };
    }
}
