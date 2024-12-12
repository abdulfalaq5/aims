namespace HCML.Mechanical.Constant
{
    public class OverPressureDemandCase
    {
        public const string Fire = "Fire";
        public const string Lossofcoolingwaterutility= "Loss of cooling water utility";
        public const string ElectricalPowersupplyfailure = "Electrical Power supply failure"; 
        public const string Blockeddischarge="Blocked discharge";
        public const string Controlvalvefailurefailsafe = "Control valve failure (fail safe)";
        public const string Controlvalvefailurefailopposite="Control valve failure (fail opposite)";
        public const string Runawaychemicalreaction= "Runaway chemical reaction";
        public const string Heatexchangertuberupture = "Heat exchanger tube rupture";
        public const string Thermalrelief ="Thermal relief";     
        public const string Liquidoverfilling= "Liquid overfilling";

        public OverPressureDemandCase(string @case, decimal efj, decimal drrf)
        {
            Case = @case;
            Efj = efj;
            DRRF = drrf;
        }

        public string Case { get; set; }
        public decimal Efj { get; set; }
        public decimal DRRF { get; set; }
        
    }
}