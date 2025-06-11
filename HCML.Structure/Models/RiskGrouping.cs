namespace HCML.Structure.Models
{
    public class RiskDataBase
    {
        public int Lof { get; set; }
        public string Cof { get; set; }

    }
    public class RiskGrouping : RiskDataBase
    {
        // public int Lof { get; set; }
        // public string Cof { get; set; }

        public int TotalPl { get; set; }
        public string PlatformNames { get;set;}

    }
    public class RiskData : RiskDataBase{
        // public int Lof { get; set; }
        // public int Cof { get; set; }
        public string PlatformName { get;set;}

        }

}
