namespace HCML.Structure.Models
{
    public class PlatformDependencyRow
    {
        public PlatformDependencyRow()
        {

        }
        public int ID { get; set; }
        public int PlatformID { get; set; }
        public decimal OilProduction { get; set; }
        public decimal GasProduction { get; set; }
        public string PlatformName { get; set; }
    }
}