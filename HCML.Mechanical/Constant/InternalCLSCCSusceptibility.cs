namespace HCML.Mechanical.Constant
{
    public class ExternalCLSCCSusceptibility
    {
        public ExternalCLSCCSusceptibility(decimal tOpMin, decimal tOpMax, string yES, string nO)
        {
            TOpMin = tOpMin;
            TOpMax = tOpMax;
            YES = yES;
            NO = nO;
        }

        public decimal TOpMin { get; set; }
        public decimal TOpMax { get; set; }
        public string YES { get;set;}
        public string NO { get; set; }

    }
    public class InternalCLSCCSusceptibility
    {
        public InternalCLSCCSusceptibility(decimal topMin, decimal topMax, string chlMax, string chl1000, string chl100, string chl10)
        {
            TOpMin=topMin;
            TOpMax = topMax;
            ChlorideMax=chlMax;
            Chloride1000 = chl1000;
            Chloride100=chl100;
            Chloride10 = chl10;
        }
        public decimal TOpMin { get; set; }
        public decimal TOpMax { get; set; }
        public string ChlorideMax { get; set; }
        public string Chloride1000 { get; set; }
        public string Chloride100 { get; set; }
        public string Chloride10 { get; set; }

    }

    public sealed class EnvironmentCof
    {
        public EnvironmentCof(int envReleaseScore, string envPotential, decimal cofValue)
        {
            EnvReleaseScore = envReleaseScore;
            EnvPotential = envPotential;
            CofValue = cofValue;
        }

        public int EnvReleaseScore { get; set; }
        public string EnvPotential { get; set; }
        public decimal CofValue { get; set; }
    }

    public sealed class VceCof
    {
        public VceCof(decimal vceFluidReleaseQuantity,string vcePotential,  decimal cofValue)
        {
            VcePotential = vcePotential;
            VceFluidReleaseQuantity = vceFluidReleaseQuantity;
            CofValue = cofValue;
        }

        public string VcePotential { get; set; }
        public decimal VceFluidReleaseQuantity { get; set; }
        public decimal CofValue { get; set; }
    }

    public sealed class ToxicityCof
    {
        public ToxicityCof( int toxicityConcentration, int toxicityLevel, decimal cofValue)
        {
            ToxicityLevel = toxicityLevel;
            ToxicityConcentration = toxicityConcentration;
            CofValue = cofValue;
        }

        public int ToxicityLevel { get; set; }
        public int ToxicityConcentration { get; set; }
        public decimal CofValue { get; set; }
    }
    public sealed class FlammabilityCof
    {
        public FlammabilityCof(int fluidReleaseQty, int flammability, decimal cofValue)
        {
            FluidReleaseQty = fluidReleaseQty;
            Flammability = flammability;
            CofValue = cofValue;
        }

        public int FluidReleaseQty { get; set; }
        public int Flammability { get; set; }
        public decimal CofValue { get; set; }

    }
    public sealed class HseCofFluidToxicities {
        public const string DieselFuel= "Diesel fuel, Light fuel oil, Sea water, Produced water";//,	0),
        public const string Gasoline =  "Gasoline, Naptha, Ethyl Alcohol, Crude oil, Ethylene glycol";//,	1),
        public const string Carbon= "Carbon Monoxide, Benzene";//,	2),
        public const string HydrogenSulphide= "Hydrogen Sulphide, Chlorine, Phenol, Sulphuric Acid, Ammonia";//,	3),
        public const string HydrogenFluoride= "Hydrogen fluoride, Hydrogen cyanide";//,	4),
    }

    public sealed class HseCofFluidFlamabilityCategories
    {
        public const string SulphurDioxideSodiumChloride  = "Sulphur dioxide, Sodium Chloride";
        public const string SulphurAmmonia ="Sulphur, Ammonia";//,1),
        public const string DieselFuelFuelOilGasoil = "Diesel fuel, Fuel oil, Gas oil";//,2),
        public const string GasolineNaphthaEthylAlcoholCrudeOil = "Gasoline, Naphtha, Ethyl alcohol, Crude Oil";//,3),
        public const string HydrogenMethaneEthanePropaneHydrogenSulphide= "Hydrogen, Methane, Ethane, Propane, Hydrogen Sulphide";//,4),

    }
    public sealed class HicSohicSusceptibility{
        public HicSohicSusceptibility(string environmentSeverity, string seamless, string erw)
        {
            EnvironmentSeverity = environmentSeverity;
            Seamless = seamless;
            Erw = erw;
        }

        public string EnvironmentSeverity { get; set; }
        public string Seamless { get; set; }
        public string Erw{ get; set; }


    }
    public class SSCSusceptibility{
        public SSCSusceptibility(string environmentSeverity, string brinnelHardnessMax, string brinnelHardness237, string brinnelHardness199)
        {
            EnvironmentSeverity = environmentSeverity;
            BrinnelHardnessMax = brinnelHardnessMax;
            BrinnelHardness237 = brinnelHardness237;
            BrinnelHardness199 = brinnelHardness199;
        }

        public string EnvironmentSeverity { get; set; }
        public string BrinnelHardnessMax { get; set; }
        public string BrinnelHardness237 { get; set; }
        public string BrinnelHardness199 { get; set; }


    }
    public class EnvironmentalSeverity
    {
        public EnvironmentalSeverity(decimal phMin, decimal phMax, string h100, string h1, string h01, string h0005)
        {
            PhMin = phMin;
            PhMax = phMax;
            H100 = h100;
            H1 = h1;
            H01 = h01;
            H0005 = h0005;
        }

        public decimal PhMin { get; set; }
        public decimal PhMax { get; set; }
        public string H100 { get;set;}
        public string H1 { get; set; }
        public string H01 { get; set; }
        public string H0005 { get; set; }

    }
}