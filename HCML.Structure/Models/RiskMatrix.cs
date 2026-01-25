using HCML.Proto;
using System.Linq;

namespace HCML.Structure.Models
{
    public class RiskMatrix : IMatrix
    {
        public RiskMatrix()
        {

        }
        public Matrix GetMatrix(int lofBin, string cofBin)
        {
            Matrix r = Risk.FirstOrDefault(d => d.POF == lofBin && d.COF == cofBin);

            if (r == null)
                r = new Matrix("E", 1, "L");

            // Risk Level sesuai HCML Risk Matrix baru: 1, 2, atau 3
            // Risk Level 1 = Low Risk (Green) -> "L"
            // Risk Level 2 = Medium Risk (Yellow) -> "M"
            // Risk Level 3 = High Risk (Red) -> "H"
            // Matrix array sudah menggunakan "L", "M", "H" langsung, jadi tidak perlu konversi lagi
            return r;
        }
        public Matrix GetInterval(int lofBin, string cofBin)
        {
            Matrix r = Interval.FirstOrDefault(d => d.POF == lofBin && d.COF == cofBin);
            if (r == null)
                r = new Matrix("E", 1, "10");
            return r;
        }

        // HCML Risk Matrix baru berdasarkan gambar:
        // Severity (1-5) x Likelihood (A-E, dengan A=Frequent, E=Remote)
        // Risk Level: 1 (Low/Green), 2 (Medium/Yellow), 3 (High/Red)
        private Matrix[] Risk = new Matrix[]
        {
                // E (Remote) - semua severity = Risk Level 1 (Low)
                new Matrix("E",1,"L"),new Matrix("E",2,"L"),new Matrix("E",3,"L"),new Matrix("E",4,"L"),new Matrix("E",5,"L"),
                // D (Unlikely) - severity 1-3 = Risk Level 1 (Low), severity 4-5 = Risk Level 2 (Medium)
                new Matrix("D",1,"L"),new Matrix("D",2,"L"),new Matrix("D",3,"L"),new Matrix("D",4,"M"),new Matrix("D",5,"M"),
                // C (Possible) - severity 1 = Risk Level 1 (Low), severity 2-3 = Risk Level 2 (Medium), severity 4-5 = Risk Level 3 (High)
                new Matrix("C",1,"L"),new Matrix("C",2,"M"),new Matrix("C",3,"M"),new Matrix("C",4,"H"),new Matrix("C",5,"H"),
                // B (Probable) - severity 1 = Risk Level 1 (Low), severity 2-3 = Risk Level 2 (Medium), severity 4-5 = Risk Level 3 (High)
                new Matrix("B",1,"L"),new Matrix("B",2,"M"),new Matrix("B",3,"M"),new Matrix("B",4,"H"),new Matrix("B",5,"H"),
                // A (Frequent) - semua severity = Risk Level 3 (High)
                new Matrix("A",1,"H"),new Matrix("A",2,"H"),new Matrix("A",3,"H"),new Matrix("A",4,"H"),new Matrix("A",5,"H"),
        };

        private Matrix[] Interval = new Matrix[]
        {
            new Matrix("E",1,"10"),new Matrix("E",2,"10"),new Matrix("E",3,"9"),new Matrix("E",4,"8"),new Matrix("E",5,"7"),
            new Matrix("D",1,"10"),new Matrix("D",2,"9"),new Matrix("D",3,"8"),new Matrix("D",4,"7"),new Matrix("D",5,"6"),
            new Matrix("C",1,"9"),new Matrix("C",2,"8"),new Matrix("C",3,"7"),new Matrix("C",4,"6"),new Matrix("C",5,"5"),
            new Matrix("B",1,"8"),new Matrix("B",2,"7"),new Matrix("B",3,"6"),new Matrix("B",4,"5"),new Matrix("B",5,"4"),
            new Matrix("A",1,"7"),new Matrix("A",2,"6"),new Matrix("A",3,"5"),new Matrix("A",4,"4"),new Matrix("A",5,"3"),
        };
    }


}
