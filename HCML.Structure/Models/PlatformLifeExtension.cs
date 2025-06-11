namespace HCML.Structure.Models
{
    public class PlatformLifeExtension
    {
        private Platform platform;

        public PlatformLifeExtension(Platform platform)
        {
            this.platform = platform;
            YearDesign = platform.YearBuild;
            DesignLife = platform.DesignLife;
            DesignLifeTo = YearDesign + DesignLife;
            ExtendedLife = platform.ServiceLifeExtension;
            YearSLERequalification = platform.YearRequalification;
            ExtendedLifeTo = ExtendedLife + YearSLERequalification;
        }

        public int YearDesign { get; internal set; }
        public int DesignLife { get; internal set; }
        public int DesignLifeTo { get; internal set; }
        public int ExtendedLife { get; internal set; }
        public int YearSLERequalification { get; internal set; }
        public int ExtendedLifeTo { get; internal set; }


    }
}