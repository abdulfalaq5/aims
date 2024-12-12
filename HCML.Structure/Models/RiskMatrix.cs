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

            if (r.Value == "I")
                r.Value = "Intolerable";
            else if (r.Value == "H")
                r.Value = "High";
            else if (r.Value == "M")
                r.Value = "Medium";
            else if (r.Value == "L")
                r.Value = "Low";

            return r;
        }
        public Matrix GetInterval(int lofBin, string cofBin)
        {
            Matrix r = Interval.FirstOrDefault(d => d.POF == lofBin && d.COF == cofBin);
            if (r == null)
                r = new Matrix("E", 1, "10");
            return r;
        }

        private Matrix[] Risk = new Matrix[]
        {
            new Matrix("E",1,"L"),new Matrix("E",2,"L"),new Matrix("E",3,"L"),new Matrix("E",4,"M"),new Matrix("E",5,"M"),
            new Matrix("D",1,"L"),new Matrix("D",2,"M"),new Matrix("D",3,"M"),new Matrix("D",4,"M"),new Matrix("D",5,"H"),
            new Matrix("C",1,"L"),new Matrix("C",2,"M"),new Matrix("C",3,"H"),new Matrix("C",4,"H"),new Matrix("C",5,"H"),
            new Matrix("B",1,"M"),new Matrix("B",2,"M"),new Matrix("B",3,"H"),new Matrix("B",4,"I"),new Matrix("B",5,"I"),
            new Matrix("A",1,"M"),new Matrix("A",2,"H"),new Matrix("A",3,"H"),new Matrix("A",4,"I"),new Matrix("A",5,"I"),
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
