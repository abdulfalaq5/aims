namespace HCML.Structure.ViewModels
{
    public class CurrentDataDto
    {
        public int ID { get; set; }
        public double Depth { get; set; }
        public double Year1 { get; set; }
        public double Year100 { get; set; }
        public PlatformViewModel Platform { get; set; }

    }
}